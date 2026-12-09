using System.Text.Json;
using System.Xml.Linq;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// Reads the project list of a solution (<c>.slnx</c>) or a solution filter (<c>.slnf</c>) in
/// the order the file gives it.
/// </summary>
internal static class SolutionReader
{
    #region Methods

    /// <summary>
    /// Returns the projects a solution or solution filter names, as paths relative to the folder
    /// holding the solution, with forward slashes.
    /// </summary>
    /// <param name="solutionPath">The absolute path of a <c>.slnx</c> or <c>.slnf</c> file.</param>
    /// <returns>The project paths, in the order the file lists them.</returns>
    public static IReadOnlyList<string> ReadProjectPaths(string solutionPath)
    {
        if (string.Equals(Path.GetExtension(solutionPath), ".slnf", StringComparison.OrdinalIgnoreCase))
        {
            using FileStream stream = File.OpenRead(solutionPath);
            using JsonDocument document = JsonDocument.Parse(stream);
            JsonElement projects = document.RootElement.GetProperty("solution").GetProperty("projects");
            List<string> paths = new List<string>();
            foreach (JsonElement project in projects.EnumerateArray())
            {
                paths.Add(Normalize(project.GetString() ?? string.Empty));
            }

            return paths;
        }

        XDocument solution = XDocument.Load(solutionPath);
        return solution.Descendants("Project")
            .Select(element => (string?)element.Attribute("Path"))
            .Where(path => !string.IsNullOrEmpty(path))
            .Select(path => Normalize(path!))
            .ToList();
    }

    /// <summary>
    /// Returns the solution a solution filter refers to, or the path itself when it is already a
    /// solution.
    /// </summary>
    /// <param name="solutionPath">The absolute path of a <c>.slnx</c> or <c>.slnf</c> file.</param>
    /// <returns>The absolute path of the solution file.</returns>
    public static string ReadSolutionFile(string solutionPath)
    {
        if (!string.Equals(Path.GetExtension(solutionPath), ".slnf", StringComparison.OrdinalIgnoreCase))
        {
            return solutionPath;
        }

        using FileStream stream = File.OpenRead(solutionPath);
        using JsonDocument document = JsonDocument.Parse(stream);
        string relative = document.RootElement.GetProperty("solution").GetProperty("path").GetString() ?? string.Empty;
        return Path.GetFullPath(Path.Combine(Path.GetDirectoryName(solutionPath) ?? string.Empty, relative));
    }

    /// <summary>
    /// Converts a project path to the form used throughout the reference: forward slashes, no
    /// leading <c>./</c>.
    /// </summary>
    /// <param name="path">The path as the solution file wrote it.</param>
    /// <returns>The normalized path.</returns>
    public static string Normalize(string path)
    {
        string normalized = path.Replace('\\', '/');
        return normalized.StartsWith("./", StringComparison.Ordinal) ? normalized[2..] : normalized;
    }

    #endregion
}
