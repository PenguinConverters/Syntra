using Microsoft.Data.SqlClient;
using PenguinConverters.Syntra.Api.Settings;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Derives the connection strings the API opens sessions with from the configured one.
/// </summary>
public sealed class SqlConnectionStrings
{
    #region Constants

    /// <summary>
    /// Application name every session of the API reports to the database.
    /// </summary>
    public const string ApplicationName = "Syntra.Api";

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SqlConnectionStrings"/> class.
    /// </summary>
    /// <param name="settings">The database settings.</param>
    /// <exception cref="InvalidOperationException">
    /// The configured connection string is empty, or carries a user name, a password or an
    /// authentication keyword.
    /// </exception>
    public SqlConnectionStrings(DatabaseSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.ConnectionString))
            throw new InvalidOperationException("Database:ConnectionString is not set.");

        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(settings.ConnectionString);

        if (!string.IsNullOrEmpty(builder.UserID)
            || !string.IsNullOrEmpty(builder.Password)
            || builder.Authentication != SqlAuthenticationMethod.NotSpecified)
        {
            throw new InvalidOperationException(
                "Database:ConnectionString must not carry a user name, a password or an authentication keyword. "
                + "Every session is opened with the identity of the caller.");
        }

        IsPooled = builder.Pooling;
        builder.ApplicationName = ApplicationName;
        builder.MinPoolSize = 0;
        builder.MaxPoolSize = settings.MaxPoolSize;
        builder.ConnectTimeout = settings.ConnectTimeoutSeconds;
        builder.LoadBalanceTimeout = settings.ConnectionLifetimeSeconds;
        builder.PoolBlockingPeriod = PoolBlockingPeriod.NeverBlock;
        builder.IntegratedSecurity = settings.Mode == DatabaseAuthenticationMode.KerberosDelegation;
        builder.ApplicationIntent = ApplicationIntent.ReadWrite;
        ReadWrite = builder.ConnectionString;

        if (settings.ReadOnlyIntentForReads)
            builder.ApplicationIntent = ApplicationIntent.ReadOnly;

        ReadOnly = builder.ConnectionString;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the connection string of a session that may write.
    /// </summary>
    public string ReadWrite { get; }

    /// <summary>
    /// Gets the connection string of a session that only reads.
    /// </summary>
    public string ReadOnly { get; }

    /// <summary>
    /// Gets a value indicating whether SqlClient pools the sessions. Pooling is on unless the
    /// configured connection string states <c>Pooling=false</c>, which is kept as configured:
    /// every request then opens and closes a physical session of its own, and the API puts no
    /// pool of its own in its place.
    /// </summary>
    public bool IsPooled { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Gets the connection string for a request.
    /// </summary>
    /// <param name="readOnly">Whether the request only reads.</param>
    /// <returns>The connection string.</returns>
    public string Get(bool readOnly)
    {
        return readOnly ? ReadOnly : ReadWrite;
    }

    /// <summary>
    /// Gets the connection string for a request of a caller that signs in with a SQL Server
    /// login. SqlClient pools a connection by its exact connection string, so every login and
    /// password has a pool of its own, and a different password never reaches a session opened
    /// with the right one.
    /// </summary>
    /// <param name="readOnly">Whether the request only reads.</param>
    /// <param name="userName">The user name of the login.</param>
    /// <param name="password">The password of the login.</param>
    /// <returns>The connection string. It holds the password and must never be logged.</returns>
    /// <remarks>
    /// The values are written by the builder, which quotes them, so neither can add or change a
    /// keyword of the connection string.
    /// </remarks>
    public string Get(bool readOnly, string userName, string password)
    {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(Get(readOnly))
        {
            UserID = userName,
            Password = password,
            PersistSecurityInfo = false
        };

        return builder.ConnectionString;
    }

    #endregion
}
