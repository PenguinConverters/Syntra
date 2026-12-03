namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// A connector a job file can name in its <c>Type</c>: the assembly name, the section it is named
/// in and the class its section is read into.
/// </summary>
/// <param name="Name">The assembly name, the value of <c>Type</c>.</param>
/// <param name="Role">The section of the job file the connector is named in.</param>
/// <param name="ConfigurationType">The class the section is deserialized into.</param>
internal sealed record Connector(string Name, ConnectorRole Role, Type ConfigurationType)
{
    #region Properties

    /// <summary>
    /// Gets the name of the connector without the <c>PenguinConverters.Syntra.</c> prefix, such
    /// as <c>Provider.ActiveDirectory</c>.
    /// </summary>
    public string ShortName => Name.StartsWith(SchemaGenerator.Prefix, StringComparison.Ordinal) ? Name[SchemaGenerator.Prefix.Length..] : Name;

    #endregion
}
