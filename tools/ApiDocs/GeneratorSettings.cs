namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// The values one run of the generator works with: what to read, where to write, and which
/// release the pages describe.
/// </summary>
internal sealed class GeneratorSettings
{
    #region Properties

    /// <summary>
    /// Gets the absolute path of the solution or solution filter whose projects are documented.
    /// </summary>
    public required string SolutionPath { get; init; }

    /// <summary>
    /// Gets the absolute path of the folder the reference is written to.
    /// </summary>
    public required string OutputPath { get; init; }

    /// <summary>
    /// Gets the release version the reference describes. It is also the name of the tag that
    /// source links point at.
    /// </summary>
    public required string Version { get; init; }

    /// <summary>
    /// Gets the commit the reference was generated from.
    /// </summary>
    public required string Commit { get; init; }

    /// <summary>
    /// Gets the web address of the repository that source links point into, without a trailing
    /// slash.
    /// </summary>
    public required string RepositoryUrl { get; init; }

    /// <summary>
    /// Gets the folder holding the solution, which is the root every source path is relative to.
    /// </summary>
    public string RepositoryRoot => Path.GetDirectoryName(this.SolutionPath) ?? string.Empty;

    #endregion
}
