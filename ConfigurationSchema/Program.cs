using System.Text;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// Writes the JSON schema of a Syntra job file, built from the connectors beside the exporter and
/// their XML documentation.
/// </summary>
internal static class Program
{
    #region Constants

    /// <summary>
    /// The file that marks the root of the repository.
    /// </summary>
    internal const string SolutionFile = "Syntra.slnx";

    /// <summary>
    /// The schema file, relative to the root of the repository.
    /// </summary>
    internal const string RepositorySchemaFile = "schemas/syntra.schema.json";

    #endregion

    #region Methods

    /// <summary>
    /// Writes the schema to the file given, or reports the documentation the connectors are
    /// missing and writes nothing. Without an argument it writes <c>schemas/syntra.schema.json</c>
    /// of the repository the exporter was built in, which is what starting the project from
    /// Visual Studio does.
    /// </summary>
    /// <param name="args">The path of the schema file to write, or nothing for the schema of the repository.</param>
    /// <returns><c>0</c> when the schema was written, <c>1</c> when documentation is missing, <c>2</c> on wrong usage.</returns>
    public static int Main(string[] args)
    {
        string? target = args.Length switch
        {
            0 => FindRepositorySchemaFile(AppContext.BaseDirectory),
            1 => args[0],
            _ => null,
        };

        if (target is null)
        {
            Console.Error.WriteLine("Usage: dotnet run --project ConfigurationSchema -- [<schema file>]");
            Console.Error.WriteLine($"       Without a file, writes {RepositorySchemaFile} of the repository containing {SolutionFile}.");
            return 2;
        }

        SchemaGenerator generator = new(XmlDocumentation.Load(AppContext.BaseDirectory));
        SchemaDocument document = generator.Generate(SchemaGenerator.FindConnectors(AppContext.BaseDirectory));

        if (document.Problems.Count > 0)
        {
            foreach (string problem in document.Problems)
            {
                Console.Error.WriteLine(problem);
            }

            Console.Error.WriteLine($"{document.Problems.Count} documentation problem(s); nothing written.");
            return 1;
        }

        string path = Path.GetFullPath(target);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, document.ToJson(), new UTF8Encoding(false));
        Console.WriteLine($"{path}: {document.Properties.Count} properties documented.");

        return 0;
    }

    /// <summary>
    /// Finds the schema file of the repository a directory lies in: the first directory, from
    /// <paramref name="start"/> upwards, that holds <c>Syntra.slnx</c> is the root.
    /// </summary>
    /// <param name="start">The directory to search from, such as the output directory of the exporter.</param>
    /// <returns>The full path of <c>schemas/syntra.schema.json</c> in that root, or <see langword="null"/> when no directory above holds the solution.</returns>
    internal static string? FindRepositorySchemaFile(string start)
    {
        DirectoryInfo? directory = new(start);

        while (directory is not null && !File.Exists(Path.Join(directory.FullName, SolutionFile)))
        {
            directory = directory.Parent;
        }

        return directory is null ? null : Path.GetFullPath(Path.Join(directory.FullName, RepositorySchemaFile));
    }

    #endregion
}
