using System.CommandLine;

namespace PenguinConverters.Syntra.ApiDocs;

/// <summary>
/// The command line of the generator.
/// </summary>
internal static class Program
{
    #region Constants

    /// <summary>
    /// The repository source links point into when none is given.
    /// </summary>
    private const string DefaultRepository = "https://github.com/PenguinConverters/Syntra";

    #endregion

    #region Methods

    /// <summary>
    /// Parses the command line and generates the reference.
    /// </summary>
    /// <param name="args">The command-line arguments.</param>
    /// <returns>The exit code: 0 when the reference was written.</returns>
    public static async Task<int> Main(string[] args)
    {
        Option<FileInfo> solution = new Option<FileInfo>("--solution")
        {
            Description = "The solution or solution filter whose projects are documented.",
            Required = true,
        };
        Option<DirectoryInfo> output = new Option<DirectoryInfo>("--out")
        {
            Description = "The folder the reference is written to. It must be empty, new, or hold an earlier reference.",
            Required = true,
        };
        Option<string> version = new Option<string>("--version")
        {
            Description = "The release version, which is also the tag source links point at.",
            Required = true,
        };
        Option<string> commit = new Option<string>("--sha")
        {
            Description = "The commit the reference is generated from.",
            Required = true,
        };
        Option<string> repository = new Option<string>("--repository")
        {
            Description = "The web address of the repository source links point into.",
            DefaultValueFactory = _ => DefaultRepository,
        };

        RootCommand command = new RootCommand("Writes the Markdown API reference of the Syntra assemblies and the Keyra SDK.");
        command.Options.Remove(command.Options.OfType<VersionOption>().Single());
        command.Options.Add(solution);
        command.Options.Add(output);
        command.Options.Add(version);
        command.Options.Add(commit);
        command.Options.Add(repository);
        command.SetAction((ParseResult result, CancellationToken cancellationToken) =>
        {
            GeneratorSettings settings = new GeneratorSettings
            {
                SolutionPath = Path.GetFullPath(result.GetRequiredValue(solution).FullName),
                OutputPath = Path.GetFullPath(result.GetRequiredValue(output).FullName),
                Version = result.GetRequiredValue(version),
                Commit = result.GetRequiredValue(commit),
                RepositoryUrl = result.GetRequiredValue(repository).TrimEnd('/'),
            };

            ReferenceGenerator generator = new ReferenceGenerator(settings, Console.Out, Console.Error);
            return generator.RunAsync(cancellationToken);
        });

        return await command.Parse(args).InvokeAsync().ConfigureAwait(false);
    }

    #endregion
}
