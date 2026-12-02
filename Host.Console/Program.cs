using Microsoft.Extensions.Logging;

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

        using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddConsole(options =>
            {
                if (schemaMode)
                    options.LogToStandardErrorThreshold = LogLevel.Trace;
            });
            builder.SetMinimumLevel(LogLevel.Information);
        });

        ILogger logger = loggerFactory.CreateLogger(nameof(Worker));

        using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        System.Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
        };

        try
        {
            Worker worker = new Worker(configurationPath, schemaMode, logger, schemaSettings);
            await worker.RunAsync(cancellationTokenSource.Token).ConfigureAwait(false);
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
    /// Writes how the host is called to the error stream.
    /// </summary>
    private static void WriteUsage()
    {
        System.Console.Error.WriteLine("Usage: CMDSYNTRA --configuration={file} [--schema [--mssql] [--key={property[,property]}] [--table={name}] [--sample={count}] [--margin={percent}]]");
        System.Console.Error.WriteLine();
        System.Console.Error.WriteLine("Arguments:");
        System.Console.Error.WriteLine("  --configuration={file}  Path to the YAML configuration file.");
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
