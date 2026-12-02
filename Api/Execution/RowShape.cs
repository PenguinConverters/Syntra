using System.Text.Json;
using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.Execution;

/// <summary>
/// The shape rows of one result are written in. A column name that holds the nesting separator
/// is a path: <c>Buttons=&gt;Approve=&gt;.Method</c> is written as the member <c>.Method</c> of
/// the object <c>Approve</c> inside the object <c>Buttons</c>. The names are parsed once per
/// result, and every row is then written from that plan.
/// </summary>
public sealed class RowShape
{
    #region Constants

    /// <summary>
    /// Name a value is written under when its column is also the parent of nested columns.
    /// </summary>
    public const string ValueMember = ".Value";

    #endregion

    #region Fields

    /// <summary>
    /// The members of a row, in the order they are written.
    /// </summary>
    private readonly List<Node> _members = new List<Node>();

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="RowShape"/> class.
    /// </summary>
    /// <param name="names">
    /// Name of each column of the result, by ordinal; a <c>null</c> leaves the column out.
    /// </param>
    public RowShape(IReadOnlyList<string?> names)
    {
        for (int ordinal = 0; ordinal < names.Count; ordinal++)
        {
            string? name = names[ordinal];

            if (name is null)
                continue;

            string[] segments = name.Split(
                CatalogColumn.NestingSeparator, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            if (segments.Length == 0)
                continue;

            List<Node> siblings = _members;
            Node? node = null;

            foreach (string segment in segments)
            {
                node = siblings.Find(candidate => string.Equals(candidate.Name, segment, StringComparison.OrdinalIgnoreCase));

                if (node is null)
                {
                    node = new Node(segment);
                    siblings.Add(node);
                }

                siblings = node.Children;
            }

            if (node!.Ordinal < 0)
                node.Ordinal = ordinal;
        }
    }

    #endregion

    #region Methods

    /// <summary>
    /// Writes one row as an object.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="values">The values of the row, by ordinal.</param>
    public void Write(Utf8JsonWriter writer, object?[] values)
    {
        writer.WriteStartObject();
        WriteMembers(writer, _members, values);
        writer.WriteEndObject();
    }

    /// <summary>
    /// Writes the members of one row into an object that is already open.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="values">The values of the row, by ordinal.</param>
    public void WriteMembers(Utf8JsonWriter writer, object?[] values)
    {
        WriteMembers(writer, _members, values);
    }

    /// <summary>
    /// Writes the members of one object.
    /// </summary>
    /// <param name="writer">The writer of the response.</param>
    /// <param name="members">The members.</param>
    /// <param name="values">The values of the row, by ordinal.</param>
    private static void WriteMembers(Utf8JsonWriter writer, List<Node> members, object?[] values)
    {
        foreach (Node member in members)
        {
            writer.WritePropertyName(member.Name);

            if (member.Children.Count == 0)
            {
                SqlValueConverter.WriteJson(writer, member.Ordinal < 0 ? null : values[member.Ordinal]);
                continue;
            }

            writer.WriteStartObject();

            if (member.Ordinal >= 0)
            {
                writer.WritePropertyName(ValueMember);
                SqlValueConverter.WriteJson(writer, values[member.Ordinal]);
            }

            WriteMembers(writer, member.Children, values);
            writer.WriteEndObject();
        }
    }

    #endregion

    #region Nested Types

    /// <summary>
    /// A member of a row: a value, an object of further members, or both.
    /// </summary>
    private sealed class Node
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// </summary>
        /// <param name="name">Name of the member.</param>
        public Node(string name)
        {
            Name = name;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the name of the member.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets or sets the ordinal of the column holding the value of the member, or a negative
        /// number when the member has no value of its own.
        /// </summary>
        public int Ordinal { get; set; } = -1;

        /// <summary>
        /// Gets the members nested below this one.
        /// </summary>
        public List<Node> Children { get; } = new List<Node>();

        #endregion
    }

    #endregion
}
