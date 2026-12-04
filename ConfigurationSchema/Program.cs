using System.Text;

namespace PenguinConverters.Syntra.ConfigurationSchema;

/// <summary>
/// Writes the JSON schema of a Syntra job file, built from the connectors beside the exporter and
/// their XML documentation.
/// </summary>
internal static class Program
{
    #region Methods

    /// <summary>
    /// Writes the schema to the file given, or reports the documentation the connectors are
    /// missing and writes nothing.
    /// </summary>
    /// <param name="args">The path of the schema file to write.</param>
    /// <returns><c>0</c> when the schema was written, <c>1</c> when documentation is missing, <c>2</c> on wrong usage.</returns>
    public static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: dotnet run --project ConfigurationSchema -- <schema file>");
            Console.Error.WriteLine("       dotnet run --project ConfigurationSchema -- schemas/syntra.schema.json");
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

        string path = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, document.ToJson(), new UTF8Encoding(false));
        Console.WriteLine($"{path}: {document.Properties.Count} properties documented.");

        return 0;
    }

    #endregion
}
