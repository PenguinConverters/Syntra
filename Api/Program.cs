using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Endpoints;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api;

/// <summary>
/// Entry point of the Syntra REST API. The API exposes the tables, views, table-valued functions
/// and stored procedures of one database, on a database session that belongs to the caller.
/// </summary>
public static class Program
{
    #region Methods

    /// <summary>
    /// Starts the application.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        ConfigureServices(builder);

        WebApplication application = builder.Build();

        application.UseHttpsRedirection();
        application.UseCors();
        application.UseAuthentication();
        application.UseAuthorization();
        application.MapSyntraApi();

        application.Run();
    }

    /// <summary>
    /// Registers the services of the application.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <exception cref="InvalidOperationException">
    /// The way callers authenticate and the way they are carried into the database do not
    /// belong together.
    /// </exception>
    public static void ConfigureServices(WebApplicationBuilder builder)
    {
        IConfiguration configuration = builder.Configuration;
        AuthenticationSettings authentication =
            configuration.GetSection(AuthenticationSettings.SectionName).Get<AuthenticationSettings>() ?? new AuthenticationSettings();
        DatabaseSettings database =
            configuration.GetSection(DatabaseSettings.SectionName).Get<DatabaseSettings>() ?? new DatabaseSettings();

        bool negotiate = authentication.Mode == AuthenticationMode.Negotiate;

        if (negotiate != (database.Mode == DatabaseAuthenticationMode.KerberosDelegation))
        {
            throw new InvalidOperationException(
                "Authentication:Mode 'Negotiate' belongs with Database:Mode 'KerberosDelegation', and 'Entra' with 'EntraOnBehalfOf'.");
        }

        builder.Services.Configure<ApiSettings>(configuration.GetSection(ApiSettings.SectionName));
        builder.Services.Configure<DatabaseSettings>(configuration.GetSection(DatabaseSettings.SectionName));
        builder.Services.Configure<AuthenticationSettings>(configuration.GetSection(AuthenticationSettings.SectionName));

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton(provider => new SqlConnectionStrings(provider.GetRequiredService<IOptions<DatabaseSettings>>().Value));
        builder.Services.AddSingleton<CatalogCache>();
        builder.Services.AddScoped<RequestServices>();
        builder.Services.AddScoped<ReadHandler>();
        builder.Services.AddScoped<ProcedureHandler>();
        builder.Services.AddScoped<MetadataHandler>();

        if (negotiate)
        {
            builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
            builder.Services.AddSingleton<ISqlConnectionFactory, KerberosDelegationConnectionFactory>();
        }
        else
        {
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(configuration.GetSection(AuthenticationSettings.EntraSectionName))
                .EnableTokenAcquisitionToCallDownstreamApi()
                .AddInMemoryTokenCaches();
            builder.Services.AddScoped<ISqlConnectionFactory, EntraOnBehalfOfConnectionFactory>();
        }

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy(ApiEndpoints.CallerPolicy, policy => ConfigureCallerPolicy(policy, authentication));
            options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
        });

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                string[] origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

                policy.WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    /// <summary>
    /// Configures what a caller has to present.
    /// </summary>
    /// <param name="policy">The policy builder.</param>
    /// <param name="authentication">The authentication settings.</param>
    /// <remarks>
    /// A caller authenticated by Windows only has to be authenticated. A caller with a bearer
    /// token has to carry the delegated scope of the API, as a user does, or its application
    /// role, as an application does.
    /// </remarks>
    private static void ConfigureCallerPolicy(AuthorizationPolicyBuilder policy, AuthenticationSettings authentication)
    {
        policy.RequireAuthenticatedUser();

        if (authentication.Mode == AuthenticationMode.Negotiate)
            return;

        policy.RequireAssertion(context =>
            context.User.Claims.Any(claim =>
                (claim.Type is "scp" or "http://schemas.microsoft.com/identity/claims/scope"
                    && claim.Value.Split(' ').Contains(authentication.Scope, StringComparer.Ordinal))
                || (claim.Type is "roles" or System.Security.Claims.ClaimTypes.Role
                    && string.Equals(claim.Value, authentication.ApplicationRole, StringComparison.Ordinal))));
    }

    #endregion
}
