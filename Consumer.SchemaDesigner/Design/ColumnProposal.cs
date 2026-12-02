using System.Globalization;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;

/// <summary>
/// The data type recommended for one property, and why.
/// </summary>
public class ColumnProposal
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ColumnProposal"/> class.
    /// </summary>
    /// <param name="name">The name of the column, which is the property name unless the job configuration states another.</param>
    /// <param name="profile">The profile the recommendation rests on, or <c>null</c> for a value the job configuration composes.</param>
    public ColumnProposal(string name, PropertyProfile? profile)
    {
        Name = name;
        Profile = profile;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the column.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the profile the recommendation rests on, or <c>null</c> for a composed value.
    /// </summary>
    public PropertyProfile? Profile { get; }

    /// <summary>
    /// Gets or sets the recommended type.
    /// </summary>
    public LogicalType Type { get; set; } = LogicalType.Text;

    /// <summary>
    /// Gets or sets the recommended length of text in characters or of binary data in bytes;
    /// <c>null</c> for no bound.
    /// </summary>
    public int? Length { get; set; }

    /// <summary>
    /// Gets or sets the total number of digits of a decimal.
    /// </summary>
    public int Precision { get; set; }

    /// <summary>
    /// Gets or sets the number of decimal places of a decimal, or of digits of the fraction of a
    /// second of a date and time.
    /// </summary>
    public int Scale { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether text needs characters outside ASCII.
    /// </summary>
    public bool Unicode { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column has to accept a missing value.
    /// </summary>
    public bool Nullable { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column is part of the key.
    /// </summary>
    public bool IsKey { get; set; }

    /// <summary>
    /// Gets what a reader should know about the recommendation: why it was made, and what in the
    /// data speaks against it.
    /// </summary>
    public List<string> Notes { get; } = new List<string>();

    #endregion

    #region Methods

    /// <summary>
    /// Describes the recommended type without reference to any target system.
    /// </summary>
    /// <returns>The type in words, such as <c>unicode text(128)</c> or <c>decimal(9,2)</c>.</returns>
    public string Describe()
    {
        string length = Length is null ? "unbounded" : Length.Value.ToString(CultureInfo.InvariantCulture);

        return Type switch
        {
            LogicalType.Boolean => "boolean",
            LogicalType.Integer32 => "integer (32-bit)",
            LogicalType.Integer64 => "integer (64-bit)",
            LogicalType.Decimal => $"decimal({Precision},{Scale})",
            LogicalType.Float => "float (double precision)",
            LogicalType.Date => "date",
            LogicalType.Timestamp => $"timestamp({Scale})",
            LogicalType.TimestampWithOffset => $"timestamp with offset({Scale})",
            LogicalType.Time => "time",
            LogicalType.Uuid => "uuid",
            LogicalType.Binary => $"binary({length})",
            _ => Unicode ? $"unicode text({length})" : $"text({length})"
        };
    }

    #endregion
}
