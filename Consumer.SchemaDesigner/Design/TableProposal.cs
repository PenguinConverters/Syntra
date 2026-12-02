using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// The schema recommended for the entities of one source.
/// </summary>
public class TableProposal
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="TableProposal"/> class.
    /// </summary>
    /// <param name="name">The name of the table or object the entities are meant for.</param>
    /// <param name="profile">The profile the recommendation rests on.</param>
    public TableProposal(string name, SourceProfile profile)
    {
        Name = name;
        Profile = profile;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the table or object the entities are meant for.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the profile the recommendation rests on.
    /// </summary>
    public SourceProfile Profile { get; }

    /// <summary>
    /// Gets the recommended columns: the properties in the order the source delivered them,
    /// followed by the columns only the job configuration states.
    /// </summary>
    public List<ColumnProposal> Columns { get; } = new List<ColumnProposal>();

    /// <summary>
    /// Gets or sets where the key comes from.
    /// </summary>
    public KeyOrigin KeyOrigin { get; set; } = KeyOrigin.None;

    /// <summary>
    /// Gets the names of the properties that each identified every entity on their own.
    /// </summary>
    public List<string> KeyCandidates { get; } = new List<string>();

    /// <summary>
    /// Gets what a reader should know about the proposal as a whole.
    /// </summary>
    public List<string> Notes { get; } = new List<string>();

    /// <summary>
    /// Gets the columns of the key, in the order they were stated, which is the order an index on
    /// the key takes them in.
    /// </summary>
    public List<ColumnProposal> Key { get; } = new List<ColumnProposal>();

    #endregion
}
