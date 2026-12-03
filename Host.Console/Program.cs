using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.Lease;
using PenguinConverters.Syntra.Logging.File;

namespace PenguinConverters.Syntra.Host.Console;

/// <summary>
/// Entry point for the Syntra console host application.
/// </summary>
public static class Program
{
    #region Fields

    /// <summary>
    /// The options of schema designer mode that take a value, each with the setting of the
    /// designer it sets.
    /// </summary>
    private static readonly Dictionary<string, string> SchemaOptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["--key"] = "key",
        ["--table"] = "tableName",
        ["--sample"] = "sampleSize",
        ["--margin"] = "lengthMargin"
    };

    #endregion

    #region Methods

    /// <summary>
    /// Main entry point. Parses command-line arguments and runs the synchronization worker.
    /// </summary>
    /// <param name="args">
    /// Command-line arguments:
    /// <list type="bullet">
    /// <item><c>--configuration={file}</c> - Path to the YAML configuration file (required).</item>
    /// <item><c>--schema</c> - Runs the schema designer instead of the target: reads the source and reports the schema it recommends.</item>
    /// <item><c>--mssql</c> - With <c>--schema</c>, adds a Microsoft SQL Server table definition to the report.</item>
    /// <item><c>--key={property[,property]}</c> - With <c>--schema</c>, the properties that identify an entity.</item>
    /// <item><c>--table={name}</c> - With <c>--schema</c>, the name of the table the proposal is made for.</item>
    /// <item><c>--sample={count}</c> - With <c>--schema</c>, the number of entities to analyse; all when left out.</item>
    /// <item><c>--margin={percent}</c> - With <c>--schema</c>, the room a recommended length leaves above the longest value.</item>
    /// </list>
    /// </param>
    /// <returns>Exit code: 0 for success, 1 for failure.</returns>
    public static async Task<int> Main(string[] args)
    {
        string? configurationPath = null;
        bool schemaMode = false;
        Dictionary<string, string?> schemaSettings = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        List<string> unknown = new List<string>();

        foreach (string arg in args)
        {
            int separator = arg.IndexOf('=');
            string name = separator < 0 ? arg : arg[..separator];
            string? value = separator < 0 ? null : arg[(separator + 1)..];

            if (name.Equals("--configuration", StringComparison.OrdinalIgnoreCase) && value is not null)
            {
                configurationPath = value;
            }
            else if (arg.Equals("--schema", StringComparison.OrdinalIgnoreCase))
            {
                schemaMode = true;
            }
            else if (arg.Equals("--mssql", StringComparison.OrdinalIgnoreCase))
            {
                schemaSettings["dialect"] = "mssql";
            }
            else if (SchemaOptions.TryGetValue(name, out string? setting) && !string.IsNullOrWhiteSpace(value))
            {
                schemaSettings[setting] = value;
            }
            else
            {
                unknown.Add(arg);
            }
        }

        if (string.IsNullOrWhiteSpace(configurationPath) || unknown.Count > 0 || (!schemaMode && schemaSettings.Count > 0))
        {
            foreach (string arg in unknown)
            {
                System.Console.Error.WriteLine($"Unknown argument: {arg}");
            }

            if (!schemaMode && schemaSettings.Count > 0)
                System.Console.Error.WriteLine("--mssql, --key, --table, --sample and --margin apply to --schema only.");

            WriteUsage();
            return 1;
        }

        configurationPath = ResolveConfigurationPath(configurationPath);

        IConfiguration configuration = LoadConfiguration();
        FileLoggerProvider fileLogger = new FileLoggerProvider(FileLoggerOptions.FromConfiguration(configuration.GetSection("Logging:File")));
        LogProblemCounter problems = new LogProblemCounter();

        using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConfiguration(configuration.GetSection("Logging"));
            builder.AddConsole(options =>
            {
                if (schemaMode)
                    options.LogToStandardErrorThreshold = LogLevel.Trace;
            });
            builder.AddProvider(fileLogger);
            builder.AddProvider(problems);
        });

        ILogger logger = loggerFactory.CreateLogger(nameof(Worker));

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        System.Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
        };

        int exitCode = await RunWorkerAsync(
            configurationPath,
            schemaMode,
            schemaSettings,
            logger,
            configuration.GetSection("Data"),
            cancellationTokenSource.Token).ConfigureAwait(false);

        fileLogger.Dispose();
        ReportProblems(problems, fileLogger);
        return exitCode;
    }

    /// <summary>
    /// Runs the worker and turns its outcome into an exit code. Problems logged along the way are not
    /// part of the code; they are reported by <see cref="ReportProblems"/>.
    /// </summary>
    /// <param name="configurationPath">The path to the YAML configuration file.</param>
    /// <param name="schemaMode">Whether to run in SchemaDesigner mode.</param>
    /// <param name="schemaSettings">The settings the command line gives the schema designer.</param>
    /// <param name="logger">The logger of the run.</param>
    /// <param name="dataStore">The <c>Data</c> section of the host configuration, which selects the data store.</param>
    /// <param name="cancellationToken">A token that stops the run.</param>
    /// <returns>0 when the run completed, 1 when it was cancelled or failed with an exception.</returns>
    private static async Task<int> RunWorkerAsync(
        string configurationPath,
        bool schemaMode,
        Dictionary<string, string?> schemaSettings,
        ILogger logger,
        IConfiguration dataStore,
        CancellationToken cancellationToken)
    {
        try
        {
            IDataLeaseProvider dataLeases = DataStoreOptions.FromConfiguration(dataStore).CreateProvider();
            Worker worker = new Worker(configurationPath, schemaMode, logger, dataLeases, schemaSettings);
            await worker.RunAsync(cancellationToken).ConfigureAwait(false);
            return 0;
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Synchronization was cancelled");
            return 1;
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unhandled exception during synchronization");
            return 1;
        }
    }

    /// <summary>
    /// Turns the configuration path given on the command line into a full path. A relative path is
    /// taken from the working directory when the file is there, and from the folder of the executable
    /// otherwise, where the data and log folders also are. A scheduler that starts the host in another
    /// directory, such as Task Scheduler in the system folder, then finds the same file as a command
    /// line started in the installation folder.
    /// </summary>
    /// <param name="path">The path given with <c>--configuration</c>.</param>
    /// <returns>The full path of the configuration file; the path under the working directory when the file is in neither place.</returns>
    internal static string ResolveConfigurationPath(string path)
    {
        string fromWorkingDirectory = Path.GetFullPath(path);

        if (Path.IsPathFullyQualified(path) || File.Exists(fromWorkingDirectory))
        {
            return fromWorkingDirectory;
        }

        string fromExecutable = Path.GetFullPath(path, AppContext.BaseDirectory);
        return File.Exists(fromExecutable) ? fromExecutable : fromWorkingDirectory;
    }

    /// <summary>
    /// Loads the configuration beside the executable: <c>appsettings.json</c>, then
    /// <c>appsettings.{DOTNET_ENVIRONMENT}.json</c> when that environment variable is set.
    /// </summary>
    /// <returns>The configuration.</returns>
    private static IConfiguration LoadConfiguration()
    {
        IConfigurationBuilder builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true);

        string? environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

        if (!string.IsNullOrWhiteSpace(environment))
        {
            builder.AddJsonFile($"appsettings.{environment}.json", optional: true);
        }

        return builder.Build();
    }

    /// <summary>
    /// Tells the operator, on the error stream, that the run logged warnings or errors and where the full
    /// log is. The exit code does not change for them: the run completed, and the problems must still be seen.
    /// </summary>
    /// <param name="problems">The counter of the warnings and errors logged.</param>
    /// <param name="fileLogger">The file logger, which names the file the details are in.</param>
    private static void ReportProblems(LogProblemCounter problems, FileLoggerProvider fileLogger)
    {
        if (problems.Errors == 0 && problems.Warnings == 0 && fileLogger.WriteFailures == 0)
        {
            return;
        }

        string details = fileLogger.CurrentFilePath ?? fileLogger.Folder;
        System.Console.Error.WriteLine(
            $"Completed with {problems.Errors} error(s) and {problems.Warnings} warning(s). Details: {details}");
    }

    /// <summary>
    /// Writes how the host is called to the error stream.
    /// </summary>
    private static void WriteUsage()
    {
        System.Console.Error.WriteLine("Usage: CMDSYNTRA --configuration={file} [--schema [--mssql] [--key={property[,property]}] [--table={name}] [--sample={count}] [--margin={percent}]]");
        System.Console.Error.WriteLine();
        System.Console.Error.WriteLine("Arguments:");
        System.Console.Error.WriteLine("  --configuration={file}  Path to the YAML configuration file. A relative path not found in the working");
        System.Console.Error.WriteLine("                          directory is taken from the folder of the executable.");
        System.Console.Error.WriteLine("  --schema                Run the schema designer instead of the target: read the source, write nothing,");
        System.Console.Error.WriteLine("                          and report the schema recommended for what the source delivered. The report goes");
        System.Console.Error.WriteLine("                          to standard output, the log to standard error.");
        System.Console.Error.WriteLine("  --mssql                 Add a Microsoft SQL Server table definition to the report.");
        System.Console.Error.WriteLine("  --key={a[,b]}           The anchor: the immutable key of the source that ties an entity to its row.");
        System.Console.Error.WriteLine("                          Without it the key of the target section is used, or a property the designer");
        System.Console.Error.WriteLine("                          finds to be unique, which then needs confirming.");
        System.Console.Error.WriteLine("  --table={name}          The table the proposal is made for. Defaults to the table of the target section,");
        System.Console.Error.WriteLine("                          or the name of the configuration.");
        System.Console.Error.WriteLine("  --sample={count}        Analyse this many entities instead of all.");
        System.Console.Error.WriteLine("  --margin={percent}      Room a recommended length leaves above the longest value seen. Default 25.");
        System.Console.Error.WriteLine();
        System.Console.Error.WriteLine("The schema designer is an assistant. Its proposal is an approximation drawn from the data the source");
        System.Console.Error.WriteLine("delivers now; it does not inspect the data types the source system declares.");
    }

    #endregion
}
