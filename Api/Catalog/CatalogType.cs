using System.Data;
using Microsoft.OData.Edm;

namespace PenguinConverters.Syntra.Api.Catalog;

/// <summary>
/// The data type of a column or parameter as the database catalog declares it.
/// </summary>
public sealed class CatalogType
{
    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="CatalogType"/> class.
    /// </summary>
    /// <param name="typeName">Name of the system type, or <c>null</c> when it has none.</param>
    /// <param name="maxLengthBytes">Maximum length in bytes; <c>-1</c> for an unbounded type.</param>
    /// <param name="precision">Precision of a numeric or temporal type.</param>
    /// <param name="scale">Scale of a numeric or temporal type.</param>
    public CatalogType(string? typeName, int maxLengthBytes, byte precision, byte scale)
    {
        TypeName = typeName ?? string.Empty;
        Precision = precision;
        Scale = scale;

        (SqlDbType dbType, EdmPrimitiveTypeKind edmKind, bool supported) = Map(TypeName);
        DbType = dbType;
        EdmKind = edmKind;
        IsSupported = supported;

        bool doubleByte = dbType is SqlDbType.NChar or SqlDbType.NVarChar;
        MaxLength = maxLengthBytes < 0 || IsLargeObject(dbType)
            ? -1
            : doubleByte ? maxLengthBytes / 2 : maxLengthBytes;
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the name of the system type.
    /// </summary>
    public string TypeName { get; }

    /// <summary>
    /// Gets the type a parameter of this type is sent as.
    /// </summary>
    public SqlDbType DbType { get; }

    /// <summary>
    /// Gets the primitive type this type is described as in the entity data model.
    /// </summary>
    public EdmPrimitiveTypeKind EdmKind { get; }

    /// <summary>
    /// Gets a value indicating whether a value of this type can be read and written by the API.
    /// </summary>
    public bool IsSupported { get; }

    /// <summary>
    /// Gets the maximum length, in characters for a character type and in bytes for a binary
    /// type; <c>-1</c> for an unbounded type.
    /// </summary>
    public int MaxLength { get; }

    /// <summary>
    /// Gets the precision of a numeric or temporal type.
    /// </summary>
    public byte Precision { get; }

    /// <summary>
    /// Gets the scale of a numeric or temporal type.
    /// </summary>
    public byte Scale { get; }

    /// <summary>
    /// Gets a value indicating whether the type holds text.
    /// </summary>
    public bool IsText => DbType is SqlDbType.Char or SqlDbType.VarChar or SqlDbType.NChar or SqlDbType.NVarChar
        or SqlDbType.Text or SqlDbType.NText or SqlDbType.Xml;

    /// <summary>
    /// Gets a value indicating whether the type holds Unicode text.
    /// </summary>
    public bool IsUnicode => DbType is SqlDbType.NChar or SqlDbType.NVarChar or SqlDbType.NText or SqlDbType.Xml;

    /// <summary>
    /// Gets a value indicating whether rows can be ordered by, and a page can be continued
    /// from, a value of this type.
    /// </summary>
    public bool IsSortable => IsSupported && MaxLength != -1 && !IsLargeObject(DbType);

    #endregion

    #region Methods

    /// <summary>
    /// Maps a system type name to the parameter type and the entity data model type.
    /// </summary>
    /// <param name="typeName">Name of the system type.</param>
    /// <returns>The parameter type, the model type, and whether the API supports the type.</returns>
    private static (SqlDbType DbType, EdmPrimitiveTypeKind EdmKind, bool Supported) Map(string typeName)
    {
        return typeName.ToLowerInvariant() switch
        {
            "bigint" => (SqlDbType.BigInt, EdmPrimitiveTypeKind.Int64, true),
            "int" => (SqlDbType.Int, EdmPrimitiveTypeKind.Int32, true),
            "smallint" => (SqlDbType.SmallInt, EdmPrimitiveTypeKind.Int16, true),
            "tinyint" => (SqlDbType.TinyInt, EdmPrimitiveTypeKind.Byte, true),
            "bit" => (SqlDbType.Bit, EdmPrimitiveTypeKind.Boolean, true),
            "decimal" or "numeric" => (SqlDbType.Decimal, EdmPrimitiveTypeKind.Decimal, true),
            "money" => (SqlDbType.Money, EdmPrimitiveTypeKind.Decimal, true),
            "smallmoney" => (SqlDbType.SmallMoney, EdmPrimitiveTypeKind.Decimal, true),
            "float" => (SqlDbType.Float, EdmPrimitiveTypeKind.Double, true),
            "real" => (SqlDbType.Real, EdmPrimitiveTypeKind.Single, true),
            "char" => (SqlDbType.Char, EdmPrimitiveTypeKind.String, true),
            "varchar" => (SqlDbType.VarChar, EdmPrimitiveTypeKind.String, true),
            "nchar" => (SqlDbType.NChar, EdmPrimitiveTypeKind.String, true),
            "nvarchar" => (SqlDbType.NVarChar, EdmPrimitiveTypeKind.String, true),
            "text" => (SqlDbType.Text, EdmPrimitiveTypeKind.String, true),
            "ntext" => (SqlDbType.NText, EdmPrimitiveTypeKind.String, true),
            "xml" => (SqlDbType.Xml, EdmPrimitiveTypeKind.String, true),
            "uniqueidentifier" => (SqlDbType.UniqueIdentifier, EdmPrimitiveTypeKind.Guid, true),
            "date" => (SqlDbType.Date, EdmPrimitiveTypeKind.Date, true),
            "time" => (SqlDbType.Time, EdmPrimitiveTypeKind.TimeOfDay, true),
            "datetime" => (SqlDbType.DateTime, EdmPrimitiveTypeKind.DateTimeOffset, true),
            "datetime2" => (SqlDbType.DateTime2, EdmPrimitiveTypeKind.DateTimeOffset, true),
            "smalldatetime" => (SqlDbType.SmallDateTime, EdmPrimitiveTypeKind.DateTimeOffset, true),
            "datetimeoffset" => (SqlDbType.DateTimeOffset, EdmPrimitiveTypeKind.DateTimeOffset, true),
            "binary" => (SqlDbType.Binary, EdmPrimitiveTypeKind.Binary, true),
            "varbinary" => (SqlDbType.VarBinary, EdmPrimitiveTypeKind.Binary, true),
            "image" => (SqlDbType.Image, EdmPrimitiveTypeKind.Binary, true),
            "timestamp" or "rowversion" => (SqlDbType.Timestamp, EdmPrimitiveTypeKind.Binary, true),
            _ => (SqlDbType.Variant, EdmPrimitiveTypeKind.None, false)
        };
    }

    /// <summary>
    /// Determines whether a type is stored as a large object regardless of its declared length.
    /// </summary>
    /// <param name="dbType">The type.</param>
    /// <returns><c>true</c> for the large object types.</returns>
    private static bool IsLargeObject(SqlDbType dbType)
    {
        return dbType is SqlDbType.Text or SqlDbType.NText or SqlDbType.Image or SqlDbType.Xml;
    }

    #endregion
}
