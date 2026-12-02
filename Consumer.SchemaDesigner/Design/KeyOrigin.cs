namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// Where the key of a proposal comes from.
/// </summary>
public enum KeyOrigin
{
    /// <summary>
    /// No key was stated and no property identified every entity.
    /// </summary>
    None,

    /// <summary>
    /// The key was given on the command line.
    /// </summary>
    CommandLine,

    /// <summary>
    /// The key was stated by the target section of the job configuration.
    /// </summary>
    Configuration,

    /// <summary>
    /// No key was stated; the designer picked the property that identified every entity.
    /// </summary>
    Suggested
}
