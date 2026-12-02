using System.Security.Claims;
using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// Opens the database session a request runs on. The session belongs to the caller: what the
/// caller may read or execute is decided by the database, not by the API.
/// </summary>
public interface ISqlConnectionFactory
{
    #region Methods

    /// <summary>
    /// Opens a connection for a caller.
    /// </summary>
    /// <param name="caller">The authenticated caller.</param>
    /// <param name="readOnly">Whether the request only reads.</param>
    /// <param name="cancellationToken">Token that cancels the opening.</param>
    /// <returns>An open connection, which the caller of this method disposes.</returns>
    /// <exception cref="ApiException">The caller cannot be carried into the database.</exception>
    Task<SqlConnection> OpenAsync(ClaimsPrincipal caller, bool readOnly, CancellationToken cancellationToken);

    #endregion
}
