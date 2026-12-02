using Microsoft.Extensions.Logging;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Output;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Source;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner;

/// <summary>
/// A consumer that writes nothing to a target. It reads every entity of one source, profiles the
/// values of each property, and reports the schema it recommends for them: an assistant for the
/// person who designs the table, not a tool that creates it.
/// </summary>
/// <remarks>
/// The recommendation is an approximation drawn from the data the source delivers now. The
/// designer does not inspect the data types the source system declares, and data delivered later
/// may differ from what it saw.
/// </remarks>
public class Consumer : Core.Target.Consumer
{
    #region Constants

    /// <summary>
    /// The caveat every output carries.
    /// </summary>
    public const string Caveat =
        "An approximation drawn from the data delivered now. The data types the source system declares are not inspected.";

    /// <summary>
    /// The number of entities between two progress messages.
    /// </summary>
    private const int ProgressInterval = 5000;

    #endregion

    #region Fields

    private Configuration _configuration = new Configuration();
    private SourceProfile? _profile;
    private bool _sampled;

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets where the report and the table definition are written. Standard output unless
    /// a host or a test sets another writer.
    /// </summary>
    public TextWriter Output { get; set; } = Console.Out;

    #endregion

    #region Methods

    /// <summary>
    /// Reads the settings of the designer from the configuration section it was handed.
    /// </summary>
    /// <remarks>
    /// The section is the target section of a job, written for another consumer. Where it cannot
    /// be read as the description of a table, the designer goes on without it: the table name and
    /// the key then come from the command line.
    /// </remarks>
    public void DeserializeAndApplyConfiguration()
    {
        try
        {
            _configuration = DeserializeConfiguration<Configuration>() ?? new Configuration();
        }
        catch (Exception exception)
        {
            Logger.LogWarning(
                "The target section of the job could not be read by the schema designer and is ignored: {Message}",
                exception.Message);
            _configuration = new Configuration();
        }
    }

    /// <inheritdoc />
    public override async Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default)
    {
        IEnumerable<string> keyProperties = StatedColumn.Resolve(_configuration)
            .Where(column => column.IsKey && column.Property is not null)
            .Select(column => column.Property!);

        _profile = new SourceProfile(keyProperties, _configuration.DistinctLimit, Math.Max(_configuration.Samples, 0));

        Logger.LogInformation("Schema designer: reading every property the source delivers.");

        await foreach (IEntity entity in provider.RetrieveAsync([PropertySelection.All], cancellationToken).ConfigureAwait(false))
        {
            _profile.Add(entity);

            if (_profile.EntityCount % ProgressInterval == 0 && _profile.EntityCount > 0)
                Logger.LogInformation("Schema designer: {Count} entities analysed.", _profile.EntityCount);

            if (_configuration.SampleSize > 0 && _profile.EntityCount >= _configuration.SampleSize)
            {
                _sampled = true;
                break;
            }
        }

        Logger.LogInformation(
            "Schema designer: {Count} entities analysed, {Properties} properties found.",
            _profile.EntityCount,
            _profile.Properties.Count);
    }

    /// <inheritdoc />
    public override async Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default)
    {
        SourceProfile profile = _profile ?? new SourceProfile([], _configuration.DistinctLimit, 0);
        TableProposal proposal = SchemaAdvisor.Propose(profile, _configuration);

        proposal.Notes.Insert(0, Caveat);

        if (_sampled)
            proposal.Notes.Add($"The analysis stopped after {profile.EntityCount:N0} entities, as asked for; the rest of the source was not read.");

        if (provider.HadErrors)
            proposal.Notes.Add("The source reported errors, so entities may be missing from the analysis.");

        ReportWriter.Write(proposal, Output);

        if (string.Equals(_configuration.Dialect, Configuration.DialectSqlServer, StringComparison.OrdinalIgnoreCase))
        {
            Output.WriteLine();
            SqlServerWriter.Write(proposal, _configuration.Schema, Output);
        }
        else if (!string.IsNullOrWhiteSpace(_configuration.Dialect))
        {
            Logger.LogWarning("No table definition is written for '{Dialect}'; the designer knows '{Known}'.", _configuration.Dialect, Configuration.DialectSqlServer);
        }

        await Output.FlushAsync(cancellationToken).ConfigureAwait(false);
    }

    #endregion
}
