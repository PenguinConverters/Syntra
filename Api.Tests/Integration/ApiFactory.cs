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

    /// <summary>
    /// Folder the file logger of the API writes to, or <c>null</c> for the configured one.
    /// </summary>
    private readonly string? _logFolder;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ApiFactory"/> class.
    /// </summary>
    /// <param name="connectionString">Connection string of the database the API serves.</param>
    /// <param name="logFolder">Folder the file logger of the API writes to, or <c>null</c> for the configured one.</param>
    public ApiFactory(string connectionString, string? logFolder = null)
    {
        _connectionString = connectionString;
        _logFolder = logFolder;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets everything the hosted API logged.
    /// </summary>
    public CapturingLoggerProvider Log { get; } = new CapturingLoggerProvider();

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

        if (_logFolder is not null)
            builder.UseSetting("Logging:File:Folder", _logFolder);

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<ILoggerProvider>(Log);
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
