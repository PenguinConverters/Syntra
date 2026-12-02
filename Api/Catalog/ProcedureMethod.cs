namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// Decides which HTTP method a stored procedure answers to.
/// </summary>
public static class ProcedureMethod
{
    #region Fields

    /// <summary>
    /// The methods a stored procedure may answer to. <c>GET</c> is not among them: a read never
    /// executes a procedure.
    /// </summary>
    private static readonly string[] AllowedMethods = ["POST", "PATCH", "PUT", "DELETE"];

    #endregion

    #region Methods

    /// <summary>
    /// Resolves the method of a stored procedure.
    /// </summary>
    /// <param name="procedureName">Name of the procedure.</param>
    /// <param name="declaredMethod">
    /// Value of the <see cref="ExtendedProperty.Method"/> property of the procedure, or
    /// <c>null</c> when it has none.
    /// </param>
    /// <returns>
    /// The declared method when it is one a procedure may answer to. Otherwise the method the
    /// suffix of the name stands for: <c>_CREATE</c> is <c>POST</c>, <c>_UPDATE</c> is
    /// <c>PATCH</c>, <c>_MERGE</c> is <c>PUT</c> and <c>_DELETE</c> is <c>DELETE</c>. Any other
    /// name is <c>POST</c>.
    /// </returns>
    public static string Resolve(string procedureName, string? declaredMethod)
    {
        if (!string.IsNullOrWhiteSpace(declaredMethod))
        {
            string declared = declaredMethod.Trim().ToUpperInvariant();

            if (Array.IndexOf(AllowedMethods, declared) >= 0)
                return declared;
        }

        int separator = procedureName.LastIndexOf('_');
        string suffix = separator < 0 ? string.Empty : procedureName[(separator + 1)..].ToUpperInvariant();

        return suffix switch
        {
            "UPDATE" => "PATCH",
            "MERGE" => "PUT",
            "DELETE" => "DELETE",
            _ => "POST"
        };
    }

    #endregion
}
