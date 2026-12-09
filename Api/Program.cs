using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Web;
using PenguinConverters.Syntra.Api.Authentication;
using PenguinConverters.Syntra.Api.Catalog;
using PenguinConverters.Syntra.Api.Endpoints;
using PenguinConverters.Syntra.Api.Execution;
using PenguinConverters.Syntra.Api.Settings;
using PenguinConverters.Syntra.Logging.File;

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

        if (!application.Services.GetRequiredService<SqlConnectionStrings>().IsPooled)
        {
            application.Logger.LogWarning(
                "Database:ConnectionString states Pooling=false. Every request opens a physical database session of its own.");
        }

        application.UseExceptionHandler();
        application.UseStatusCodePages(status => ApiErrors.WriteAsync(
            status.HttpContext, ApiErrors.FromStatus(status.HttpContext.Response.StatusCode)));
        application.UseHttpsRedirection();

        SwaggerUISettings swaggerUI = application.Services.GetRequiredService<IOptions<SwaggerUISettings>>().Value;

        if (swaggerUI.Enabled)
        {
            application.UseSwaggerUI(options =>
            {
                options.RoutePrefix = swaggerUI.RoutePrefix.Trim('/');
                options.DocumentTitle = "Syntra API";
                options.SwaggerEndpoint(GetOpenApiUrl(options.RoutePrefix), "Syntra API");
            });
        }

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

        if (database.Mode != GetDatabaseMode(authentication.Mode))
        {
            throw new InvalidOperationException(
                "Authentication:Mode 'Entra' belongs with Database:Mode 'EntraOnBehalfOf', 'Negotiate' with "
                + "'KerberosDelegation', and 'Basic' with 'SqlPassword'.");
        }

        SwaggerUISettings swaggerUI =
            configuration.GetSection(SwaggerUISettings.SectionName).Get<SwaggerUISettings>() ?? new SwaggerUISettings();

        if (swaggerUI.Enabled && authentication.Mode == AuthenticationMode.Entra)
        {
            throw new InvalidOperationException(
                "Api:SwaggerUI cannot be enabled with Authentication:Mode 'Entra': the OpenAPI description it loads "
                + "requires a bearer token, which the page cannot obtain before it has loaded.");
        }

        builder.Services.Configure<ApiSettings>(configuration.GetSection(ApiSettings.SectionName));
        builder.Services.Configure<SwaggerUISettings>(configuration.GetSection(SwaggerUISettings.SectionName));
        builder.Services.Configure<DatabaseSettings>(configuration.GetSection(DatabaseSettings.SectionName));
        builder.Services.Configure<AuthenticationSettings>(configuration.GetSection(AuthenticationSettings.SectionName));

        IConfigurationSection fileLog = configuration.GetSection("Logging:File");

        if (fileLog.Exists())
            builder.Services.AddSingleton<ILoggerProvider>(_ => new FileLoggerProvider(FileLoggerOptions.FromConfiguration(fileLog)));

        builder.Services.AddExceptionHandler<ApiExceptionHandler>();
        builder.Services.AddProblemDetails();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton(provider => new SqlConnectionStrings(provider.GetRequiredService<IOptions<DatabaseSettings>>().Value));
        builder.Services.AddSingleton<CatalogCache>();
        builder.Services.AddScoped<RequestServices>();
        builder.Services.AddScoped<ReadHandler>();
        builder.Services.AddScoped<ProcedureHandler>();
        builder.Services.AddScoped<MetadataHandler>();

        if (authentication.Mode == AuthenticationMode.Negotiate)
        {
            builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();
            builder.Services.AddSingleton<ISqlConnectionFactory, KerberosDelegationConnectionFactory>();
        }
        else if (authentication.Mode == AuthenticationMode.Basic)
        {
            builder.Services.AddAuthentication(SqlLoginAuthenticationHandler.SchemeName)
                .AddScheme<SqlLoginAuthenticationOptions, SqlLoginAuthenticationHandler>(
                    SqlLoginAuthenticationHandler.SchemeName,
                    options => configuration.GetSection(SqlLoginAuthenticationOptions.SectionName).Bind(options));
            builder.Services.AddSingleton<ISqlConnectionFactory, SqlLoginConnectionFactory>();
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
    /// Gets the way a caller is carried into the database that belongs with the way it
    /// authenticates.
    /// </summary>
    /// <param name="mode">How a caller authenticates.</param>
    /// <returns>How the caller is carried into the database.</returns>
    internal static DatabaseAuthenticationMode GetDatabaseMode(AuthenticationMode mode)
    {
        return mode switch
        {
            AuthenticationMode.Negotiate => DatabaseAuthenticationMode.KerberosDelegation,
            AuthenticationMode.Basic => DatabaseAuthenticationMode.SqlPassword,
            _ => DatabaseAuthenticationMode.EntraOnBehalfOf
        };
    }

    /// <summary>
    /// Gets the address of the OpenAPI description relative to the Swagger UI page, so the page
    /// finds it also when the API is hosted under a path base, as an IIS application is.
    /// </summary>
    /// <param name="routePrefix">The path the page is served under, without leading or trailing slash.</param>
    /// <returns>The relative address of <c>api/openapi.json</c>.</returns>
    internal static string GetOpenApiUrl(string routePrefix)
    {
        int depth = routePrefix.Length == 0 ? 0 : routePrefix.Count(character => character == '/') + 1;

        return string.Concat(Enumerable.Repeat("../", depth)) + "api/openapi.json";
    }

    /// <summary>
    /// Configures what a caller has to present.
    /// </summary>
    /// <param name="policy">The policy builder.</param>
    /// <param name="authentication">The authentication settings.</param>
    /// <remarks>
    /// A caller authenticated by Windows or by a SQL Server login only has to be authenticated.
    /// A caller with a bearer token has to carry the delegated scope of the API, as a user does,
    /// or its application role, as an application does.
    /// </remarks>
    private static void ConfigureCallerPolicy(AuthorizationPolicyBuilder policy, AuthenticationSettings authentication)
    {
        policy.RequireAuthenticatedUser();

        if (authentication.Mode != AuthenticationMode.Entra)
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
