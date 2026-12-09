using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Hosts the API in memory against one database, with callers that authenticate with the user
/// name and password of a SQL Server login. Nothing of the authentication is replaced: the
/// requests run through the same handler and connection factory a deployment uses. Shapes are
/// held for a minute, as in a deployment, so one login can warm the cache for another.
/// </summary>
internal sealed class SqlLoginApiFactory : WebApplicationFactory<ApiSettings>
{
    #region Fields

    /// <summary>
    /// Connection string of the database the API serves.
    /// </summary>
    private readonly string _connectionString;

    /// <summary>
    /// Number of seconds a pooled connection and an accepted credential are kept.
    /// </summary>
    private readonly int _lifetimeSeconds;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlLoginApiFactory"/> class.
    /// </summary>
    /// <param name="connectionString">Connection string of the database the API serves.</param>
    /// <param name="lifetimeSeconds">Number of seconds a pooled connection and an accepted credential are kept.</param>
    public SqlLoginApiFactory(string connectionString, int lifetimeSeconds)
    {
        _connectionString = connectionString;
        _lifetimeSeconds = lifetimeSeconds;
        ClientOptions.BaseAddress = new Uri("https://localhost");
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Authentication:Mode", "Basic");
        builder.UseSetting("Database:Mode", "SqlPassword");
        builder.UseSetting("Database:ConnectionString", _connectionString);
        builder.UseSetting("Database:MaxPoolSize", "4");
        builder.UseSetting("Database:ConnectionLifetimeSeconds", _lifetimeSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture));
        builder.UseSetting("Api:CatalogRefreshSeconds", "60");
    }

    #endregion
}
