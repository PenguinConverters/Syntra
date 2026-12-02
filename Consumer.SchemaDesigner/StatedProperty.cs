namespace PenguinConverters.Syntra.Consumer.SchemaDesigner;

/// <summary>
/// A column the target section of a job configuration states, as a table consumer reads it.
/// </summary>
public class StatedProperty
{
    #region Properties

    /// <summary>
    /// Gets or sets the value the column is filled with: a placeholder naming a property, a
    /// constant, or text composed of both. Empty for the property named like the column.
    /// </summary>
    public string? Value { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the column is part of the key.
    /// </summary>
    public bool PrimaryKey { get; set; }

    #endregion
}
