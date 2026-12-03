namespace PenguinConverters.Syntra.Lease;

/// <summary>
/// The names the data of a synchronization can be kept under. Each store takes the one that fits it: the file
/// store the name of the configuration file, the Azure blob store the object namespace.
/// </summary>
/// <param name="ConfigurationName">The name of the configuration file without its extension, usable as a file name.</param>
/// <param name="ObjectNamespace">
/// The <c>ObjectNamespace</c> of the configuration; a configuration that sets none falls back to the name of its file.
/// </param>
public readonly record struct DataKey(string ConfigurationName, string ObjectNamespace);
