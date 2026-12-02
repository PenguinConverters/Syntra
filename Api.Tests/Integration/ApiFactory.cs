using System.Security.Claims;
using System.Security.Principal;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Hosts the API in memory against one database. A request is authenticated as the Windows
/// identity of the test process, so every session is opened through the same impersonating
/// connection factory a deployment on Windows uses.
/// </summary>
internal sealed class ApiFactory : WebApplicationFactory<ApiSettings>
{
    #region Constants

    /// <summary>
    /// Name of the authentication scheme that stands in for Negotiate.
    /// </summary>
    private const string TestScheme = "Test";

    /// <summary>
    /// Name of the Negotiate scheme, which the in-memory server cannot run and which is
    /// therefore taken out.
    /// </summary>
    private const string NegotiateScheme = "Negotiate";

    #endregion

    #region Fields

    /// <summary>
    /// Connection string of the database the API serves.
    /// </summary>
    private readonly string _connectionString;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiFactory"/> class.
    /// </summary>
    /// <param name="connectionString">Connection string of the database the API serves.</param>
    public ApiFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Authentication:Mode", "Negotiate");
        builder.UseSetting("Database:Mode", "KerberosDelegation");
        builder.UseSetting("Database:ConnectionString", _connectionString);
        builder.UseSetting("Database:RequireKerberos", "false");
        builder.UseSetting("Database:MaxPoolSize", "4");
        builder.UseSetting("Api:CatalogRefreshSeconds", "0");

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(TestScheme)
                .AddScheme<AuthenticationSchemeOptions, CurrentUserHandler>(TestScheme, _ => { });
            services.PostConfigure<AuthenticationOptions>(options =>
            {
                if (options.Schemes is IList<AuthenticationSchemeBuilder> schemes
                    && options.SchemeMap.Remove(NegotiateScheme, out AuthenticationSchemeBuilder? negotiate))
                {
                    schemes.Remove(negotiate);
                }

                options.DefaultAuthenticateScheme = TestScheme;
                options.DefaultChallengeScheme = TestScheme;
                options.DefaultScheme = TestScheme;
            });
        });
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// Authenticates every request as the Windows identity of the test process.
    /// </summary>
    private sealed class CurrentUserHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrentUserHandler"/> class.
        /// </summary>
        /// <param name="options">The options of the scheme.</param>
        /// <param name="logger">The logger factory.</param>
        /// <param name="encoder">The URL encoder.</param>
        public CurrentUserHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        #endregion

        #region Methods

        /// <inheritdoc />
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!OperatingSystem.IsWindows())
                return Task.FromResult(AuthenticateResult.Fail("The fixture needs Windows."));

            ClaimsPrincipal principal = new ClaimsPrincipal(WindowsIdentity.GetCurrent());

            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, TestScheme)));
        }

        #endregion
    }

    #endregion
}
