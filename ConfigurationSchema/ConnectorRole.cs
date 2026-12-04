namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// The section of a job file a connector is named in.
/// </summary>
internal enum ConnectorRole
{
    /// <summary>
    /// A provider, named in <c>Source</c>, that reads the objects of a run.
    /// </summary>
    Source,

    /// <summary>
    /// A consumer, named in <c>Target</c>, that writes the objects of a run.
    /// </summary>
    Target,
}
