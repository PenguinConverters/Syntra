using System.Buffers.Binary;
using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Syntra.ActiveDirectory.Ldap;

namespace PenguinConverters.Syntra.ActiveDirectory;

/// <summary>
/// Reads the attribute definitions of the Active Directory schema and turns them into decoders
/// that cast the bytes of an attribute to the .NET type and shape the schema declares.
/// </summary>
/// <remarks>
/// A decoder receives every value of one attribute and returns what is surfaced for it: a scalar
/// for an attribute the schema declares single-valued, an array for one it declares multi-valued,
/// whatever number of values an object happens to hold. A decoder registered for an attribute
/// name on <see cref="Connection.DecodersByName"/> replaces the one derived here.
/// </remarks>
public class SchemaProvider
{
    #region Constants

    /// <summary>Bytes preceding the sub-authorities: revision, count, and the 6-byte identifier authority.</summary>
    private const int SidHeaderLength = 8;

    /// <summary>Each sub-authority is a little-endian 32-bit value.</summary>
    private const int SidSubAuthorityLength = 4;

    /// <summary>The SID structure stores the sub-authority count in a single byte, but Windows caps it at 15.</summary>
    private const int SidMaximumSubAuthorityCount = 15;

    /// <summary>The RootDSE attribute naming the schema partition.</summary>
    private const string SchemaNamingContextAttribute = "schemaNamingContext";

    /// <summary>The filter selecting every attribute definition that declares a syntax.</summary>
    private const string AttributeSchemaFilter = "(&(objectClass=attributeSchema)(oMSyntax=*)(attributeSyntax=*))";

    /// <summary>The schema attribute holding the name an attribute is addressed by over LDAP.</summary>
    private const string DisplayNameAttribute = "lDAPDisplayName";

    /// <summary>The schema attribute holding the number that refines the attribute syntax.</summary>
    private const string OMSyntaxAttribute = "oMSyntax";

    /// <summary>The schema attribute holding the syntax object identifier.</summary>
    private const string AttributeSyntaxAttribute = "attributeSyntax";

    /// <summary>The schema attribute stating whether an attribute holds one value only.</summary>
    private const string SingleValuedAttribute = "isSingleValued";

    /// <summary>The largest file time that still denotes a point in time rather than never.</summary>
    private const long FileTimeNever = 0x7FFFFFFFFFFFFFFF;

    /// <summary>The RootDSE attribute naming the configuration partition.</summary>
    private const string ConfigurationNamingContextAttribute = "configurationNamingContext";

    /// <summary>The filter selecting every class and attribute definition.</summary>
    private const string SchemaObjectFilter = "(schemaIDGUID=*)";

    /// <summary>The schema attribute holding the GUID access control entries name a class or attribute by.</summary>
    private const string SchemaIdGuidAttribute = "schemaIDGUID";

    /// <summary>The pattern of the container of extended rights, property sets and validated writes below the configuration partition.</summary>
    private const string ExtendedRightsContainerPattern = "CN=Extended-Rights,{0}";

    /// <summary>The filter selecting every extended right, property set and validated write.</summary>
    private const string ControlAccessRightFilter = "(objectClass=controlAccessRight)";

    /// <summary>The attribute holding the name of an extended right, property set or validated write.</summary>
    private const string CommonNameAttribute = "cn";

    /// <summary>The attribute holding the GUID access control entries name an extended right, property set or validated write by.</summary>
    private const string RightsGuidAttribute = "rightsGuid";

    #endregion

    #region Fields

    private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

    private readonly Connection _connection;
    private readonly ILogger _logger;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SchemaProvider"/> class.
    /// </summary>
    /// <param name="connection">The LDAP connection to use for schema queries.</param>
    /// <param name="logger">The logger instance.</param>
    public SchemaProvider(Connection connection, ILogger? logger = null)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _logger = logger ?? NullLogger.Instance;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Asynchronously reads every attribute definition of the directory schema.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the schema query.</param>
    /// <returns>The attribute definitions keyed by LDAP display name, compared without regard to case.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the server does not name a schema partition.</exception>
    /// <exception cref="DirectoryRequestException">Thrown when the schema cannot be read.</exception>
    public async Task<Dictionary<string, AttributeSchema>> GetAttributesAsync(CancellationToken cancellationToken = default)
    {
        Dictionary<string, AttributeSchema> attributes = new Dictionary<string, AttributeSchema>(StringComparer.OrdinalIgnoreCase);

        string? schemaNamingContext = null;

        await foreach (SearchEntry rootDse in _connection
            .SearchAsync(string.Empty, "(objectClass=*)", SearchScope.Base, [SchemaNamingContextAttribute], false, cancellationToken)
            .ConfigureAwait(false))
        {
            schemaNamingContext = ReadText(rootDse, SchemaNamingContextAttribute);
        }

        if (string.IsNullOrEmpty(schemaNamingContext))
        {
            throw new InvalidOperationException(
                "The directory server did not name a schema partition, so the attribute definitions cannot be read.");
        }

        string[] schemaAttributes = [DisplayNameAttribute, OMSyntaxAttribute, AttributeSyntaxAttribute, SingleValuedAttribute];

        await foreach (SearchEntry entry in _connection
            .SearchAsync(schemaNamingContext, AttributeSchemaFilter, SearchScope.OneLevel, schemaAttributes, false, cancellationToken)
            .ConfigureAwait(false))
        {
            string? name = ReadText(entry, DisplayNameAttribute);
            string? attributeSyntax = ReadText(entry, AttributeSyntaxAttribute);

            if (string.IsNullOrEmpty(name)
                || string.IsNullOrEmpty(attributeSyntax)
                || !int.TryParse(ReadText(entry, OMSyntaxAttribute), NumberStyles.Integer, CultureInfo.InvariantCulture, out int omSyntax))
            {
                continue;
            }

            bool isSingleValued = string.Equals(
                ReadText(entry, SingleValuedAttribute), "TRUE", StringComparison.OrdinalIgnoreCase);

            attributes[name] = new AttributeSchema(
                name, attributeSyntax, omSyntax, isSingleValued, MapType(attributeSyntax, omSyntax));
        }

        _logger.LogInformation("Loaded {Count} attribute definition(s) from the directory schema.", attributes.Count);

        return attributes;
    }

    /// <summary>
    /// Asynchronously reads the names of the GUIDs an access control entry limits its rights by:
    /// the <c>schemaIDGUID</c> of every class and attribute, by LDAP display name, and the
    /// <c>rightsGuid</c> of every extended right, property set and validated write, by common
    /// name. Any account that may read the directory can read both.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the queries.</param>
    /// <returns>The names keyed by GUID.</returns>
    /// <exception cref="DirectoryRequestException">Thrown when the schema or the extended rights cannot be read.</exception>
    public async Task<Dictionary<Guid, string>> GetObjectTypeNamesAsync(CancellationToken cancellationToken = default)
    {
        Dictionary<Guid, string> names = new Dictionary<Guid, string>();
        string? schemaNamingContext = null;
        string? configurationNamingContext = null;

        await foreach (SearchEntry rootDse in _connection
            .SearchAsync(
                string.Empty,
                "(objectClass=*)",
                SearchScope.Base,
                [SchemaNamingContextAttribute, ConfigurationNamingContextAttribute],
                false,
                cancellationToken)
            .ConfigureAwait(false))
        {
            schemaNamingContext = ReadText(rootDse, SchemaNamingContextAttribute);
            configurationNamingContext = ReadText(rootDse, ConfigurationNamingContextAttribute);
        }

        if (!string.IsNullOrEmpty(schemaNamingContext))
        {
            await foreach (SearchEntry entry in _connection
                .SearchAsync(
                    schemaNamingContext,
                    SchemaObjectFilter,
                    SearchScope.OneLevel,
                    [DisplayNameAttribute, SchemaIdGuidAttribute],
                    false,
                    cancellationToken)
                .ConfigureAwait(false))
            {
                string? name = ReadText(entry, DisplayNameAttribute);

                if (name is not null
                    && entry.Attributes.TryGetValue(SchemaIdGuidAttribute, out byte[][]? values)
                    && values.Length > 0
                    && values[0].Length == 16)
                {
                    names.TryAdd(new Guid(values[0]), name);
                }
            }
        }

        if (!string.IsNullOrEmpty(configurationNamingContext))
        {
            string container = string.Format(CultureInfo.InvariantCulture, ExtendedRightsContainerPattern, configurationNamingContext);

            await foreach (SearchEntry entry in _connection
                .SearchAsync(
                    container,
                    ControlAccessRightFilter,
                    SearchScope.OneLevel,
                    [CommonNameAttribute, RightsGuidAttribute],
                    false,
                    cancellationToken)
                .ConfigureAwait(false))
            {
                string? name = ReadText(entry, CommonNameAttribute);

                if (name is not null && Guid.TryParse(ReadText(entry, RightsGuidAttribute), out Guid rightsGuid))
                {
                    names.TryAdd(rightsGuid, name);
                }
            }
        }

        _logger.LogInformation("Loaded {Count} schema and extended right name(s) for access control entries.", names.Count);

        return names;
    }

    /// <summary>
    /// Asynchronously reads the directory schema and builds one decoder per attribute, casting to
    /// the type and shape the schema declares.
    /// </summary>
    /// <param name="cancellationToken">A token to signal cancellation of the schema query.</param>
    /// <returns>A dictionary mapping attribute names (case-insensitive) to decoder functions.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the server does not name a schema partition.</exception>
    /// <exception cref="DirectoryRequestException">Thrown when the schema cannot be read.</exception>
    public async Task<Dictionary<string, Func<byte[][], object?>>> GetDecodersAsync(
        CancellationToken cancellationToken = default)
    {
        Dictionary<string, AttributeSchema> attributes = await GetAttributesAsync(cancellationToken).ConfigureAwait(false);

        return CreateDecoders(attributes.Values);
    }

    /// <summary>
    /// Builds one decoder per attribute definition.
    /// </summary>
    /// <param name="attributes">The attribute definitions.</param>
    /// <returns>A dictionary mapping attribute names (case-insensitive) to decoder functions.</returns>
    public static Dictionary<string, Func<byte[][], object?>> CreateDecoders(IEnumerable<AttributeSchema> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        Dictionary<string, Func<byte[][], object?>> decoders =
            new Dictionary<string, Func<byte[][], object?>>(StringComparer.OrdinalIgnoreCase);

        foreach (AttributeSchema attribute in attributes)
        {
            decoders[attribute.Name] = CreateDecoder(attribute.Type, attribute.IsSingleValued);
        }

        return decoders;
    }

    /// <summary>
    /// Maps an attribute syntax and its refining <c>oMSyntax</c> to the representation its values are cast to.
    /// </summary>
    /// <param name="attributeSyntax">The <c>attributeSyntax</c> object identifier.</param>
    /// <param name="omSyntax">The <c>oMSyntax</c> number.</param>
    /// <returns>The representation; <see cref="AttributeType.String"/> for every syntax that is textual on the wire.</returns>
    public static AttributeType MapType(string? attributeSyntax, int omSyntax)
    {
        return attributeSyntax switch
        {
            "2.5.5.8" => AttributeType.Boolean,
            "2.5.5.9" => AttributeType.Integer,
            "2.5.5.16" => AttributeType.LargeInteger,
            "2.5.5.11" => AttributeType.DateTime,
            "2.5.5.17" => AttributeType.Sid,
            "2.5.5.10" => AttributeType.Base64,
            "2.5.5.15" => AttributeType.Base64,
            _ => AttributeType.String
        };
    }

    /// <summary>
    /// Returns the function that casts a single value to a representation.
    /// </summary>
    /// <param name="type">The representation to cast to.</param>
    /// <returns>The function casting one value.</returns>
    public static Func<byte[], object?> GetElementDecoder(AttributeType type)
    {
        return type switch
        {
            AttributeType.Boolean => DecoderBoolean,
            AttributeType.Integer => DecoderInteger,
            AttributeType.LargeInteger => DecoderLargeInteger,
            AttributeType.DateTime => DecoderDateTime,
            AttributeType.FileTime => DecoderFileTime,
            AttributeType.Guid => DecoderObjectGUID,
            AttributeType.Sid => DecoderObjectSID,
            AttributeType.Base64 => DecoderBase64,
            AttributeType.Bytes => DecoderOctetString,
            _ => DecoderUnicode
        };
    }

    /// <summary>
    /// Builds the decoder of an attribute from its representation and shape.
    /// </summary>
    /// <param name="type">The representation each value is cast to.</param>
    /// <param name="singleValued">
    /// <c>true</c> to surface the first value as a scalar; <c>false</c> to surface every value as an array.
    /// </param>
    /// <returns>The decoder.</returns>
    public static Func<byte[][], object?> CreateDecoder(AttributeType type, bool singleValued)
    {
        Func<byte[], object?> element = GetElementDecoder(type);

        return singleValued ? Scalar(element) : Array(element);
    }

    /// <summary>
    /// Builds a decoder that surfaces the first value of an attribute as a scalar.
    /// </summary>
    /// <param name="element">The function casting one value.</param>
    /// <returns>A decoder returning the cast first value, or <c>null</c> when the attribute holds none.</returns>
    public static Func<byte[][], object?> Scalar(Func<byte[], object?> element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return values => values.Length == 0 ? null : element(values[0]);
    }

    /// <summary>
    /// Builds a decoder that surfaces every value of an attribute as an array, whatever their number.
    /// </summary>
    /// <param name="element">The function casting one value.</param>
    /// <returns>A decoder returning an <see cref="T:object[]"/> with one cast element per value.</returns>
    public static Func<byte[][], object?> Array(Func<byte[], object?> element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return values =>
        {
            object?[] result = new object?[values.Length];

            for (int index = 0; index < values.Length; index++)
            {
                result[index] = element(values[index]);
            }

            return result;
        };
    }

    /// <summary>
    /// Wraps a decoder so that it surfaces only the first element of what the decoder returns.
    /// </summary>
    /// <param name="decoder">The decoder to flatten.</param>
    /// <returns>A decoder returning a scalar.</returns>
    public static Func<byte[][], object?> Flatten(Func<byte[][], object?> decoder)
    {
        ArgumentNullException.ThrowIfNull(decoder);

        return values =>
        {
            object? decoded = decoder(values);

            return decoded is object?[] array ? array.FirstOrDefault() : decoded;
        };
    }

    /// <summary>
    /// Applies an override to the decoder of an attribute.
    /// </summary>
    /// <param name="schema">The definition the schema declares for the attribute, or <c>null</c> when it declares none.</param>
    /// <param name="attributeOverride">The override to apply.</param>
    /// <returns>The decoder honouring the override, falling back to the schema for what it leaves unset.</returns>
    /// <exception cref="ArgumentException">Thrown when the override names an unknown <see cref="AttributeType"/>.</exception>
    public static Func<byte[][], object?> CreateDecoder(AttributeSchema? schema, AttributeOverride attributeOverride)
    {
        ArgumentNullException.ThrowIfNull(attributeOverride);

        AttributeType type = schema?.Type ?? AttributeType.String;

        if (!string.IsNullOrWhiteSpace(attributeOverride.Type)
            && !Enum.TryParse(attributeOverride.Type, true, out type))
        {
            throw new ArgumentException(
                $"'{attributeOverride.Type}' is not an attribute type. Use one of: {string.Join(", ", Enum.GetNames<AttributeType>())}.",
                nameof(attributeOverride));
        }

        bool singleValued = attributeOverride.MultiValue.HasValue
            ? !attributeOverride.MultiValue.Value
            : schema?.IsSingleValued ?? false;

        return CreateDecoder(type, singleValued);
    }

    /// <summary>
    /// Decodes an attribute the schema says nothing about: each value becomes text when its bytes
    /// are well-formed UTF-8 and Base64 otherwise, surfaced as a scalar for one value and as an
    /// array for several.
    /// </summary>
    /// <param name="values">Every value of the attribute.</param>
    /// <returns>The decoded value or values, or <c>null</c> when the attribute holds none.</returns>
    public static object? DecodeDefault(byte[][] values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length == 0)
        {
            return null;
        }

        if (values.Length == 1)
        {
            return DecodeTextOrBase64(values[0]);
        }

        object?[] result = new object?[values.Length];

        for (int index = 0; index < values.Length; index++)
        {
            result[index] = DecodeTextOrBase64(values[index]);
        }

        return result;
    }

    /// <summary>
    /// Decodes one value as text when its bytes are well-formed UTF-8, and as Base64 otherwise.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>The text or the Base64 form of the value.</returns>
    private static string DecodeTextOrBase64(byte[] bytes)
    {
        try
        {
            return StrictUtf8.GetString(bytes);
        }
        catch (ArgumentException)
        {
            return Convert.ToBase64String(bytes);
        }
    }

    /// <summary>
    /// Reads the first value of an attribute of a search entry as text.
    /// </summary>
    /// <param name="entry">The entry to read from.</param>
    /// <param name="attributeName">The attribute to read.</param>
    /// <returns>The text, or <c>null</c> when the attribute is absent or empty.</returns>
    private static string? ReadText(SearchEntry entry, string attributeName)
    {
        return entry.Attributes.TryGetValue(attributeName, out byte[][]? values) && values.Length > 0
            ? Encoding.UTF8.GetString(values[0])
            : null;
    }

    /// <summary>
    /// Decodes a byte array to a boolean value.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>A boolean value.</returns>
    public static object? DecoderBoolean(byte[] bytes)
    {
        string value = Encoding.UTF8.GetString(bytes);
        return string.Equals(value, "TRUE", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Decodes a byte array to a 32-bit integer.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>An integer value, or the text itself when it is not a 32-bit number.</returns>
    public static object? DecoderInteger(byte[] bytes)
    {
        string value = Encoding.UTF8.GetString(bytes);
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? result : value;
    }

    /// <summary>
    /// Decodes a byte array to a 64-bit integer (large integer).
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>A long value, or the text itself when it is not a 64-bit number.</returns>
    public static object? DecoderLargeInteger(byte[] bytes)
    {
        string value = Encoding.UTF8.GetString(bytes);
        return long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long result) ? result : value;
    }

    /// <summary>
    /// Decodes a byte array holding a 64-bit file time, as <c>lastLogonTimestamp</c>,
    /// <c>pwdLastSet</c> and <c>accountExpires</c> do, to a UTC <see cref="DateTime"/>.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>
    /// The point in time, or <c>null</c> for <c>0</c> and for the largest value, both of which the
    /// directory uses to mean never.
    /// </returns>
    public static object? DecoderFileTime(byte[] bytes)
    {
        string value = Encoding.UTF8.GetString(bytes);

        if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long fileTime)
            || fileTime <= 0
            || fileTime >= FileTimeNever)
        {
            return null;
        }

        try
        {
            return DateTime.FromFileTimeUtc(fileTime);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    /// <summary>
    /// Decodes a byte array to Base64 text, which survives every serialization a value passes through.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>The Base64 text.</returns>
    public static object? DecoderBase64(byte[] bytes)
    {
        return Convert.ToBase64String(bytes);
    }

    /// <summary>
    /// Decodes a byte array to a <see cref="DateTime"/> from generalized time format.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>A DateTime value, or <c>null</c> if parsing fails.</returns>
    public static object? DecoderDateTime(byte[] bytes)
    {
        string value = Encoding.UTF8.GetString(bytes);

        // Generalized time format: yyyyMMddHHmmss.0Z
        if (value.Length >= 14)
        {
            string dateStr = value[..14];
            if (DateTime.TryParseExact(dateStr, "yyyyMMddHHmmss",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.AssumeUniversal, out DateTime dt))
            {
                return dt.ToUniversalTime();
            }
        }

        return null;
    }

    /// <summary>
    /// Decodes a byte array to a Unicode string.
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>A string value.</returns>
    public static object? DecoderUnicode(byte[] bytes)
    {
        return Encoding.UTF8.GetString(bytes);
    }

    /// <summary>
    /// Decodes a byte array as a raw octet string (returns the byte array as-is).
    /// </summary>
    /// <param name="bytes">The raw attribute value.</param>
    /// <returns>The byte array.</returns>
    public static object? DecoderOctetString(byte[] bytes)
    {
        return bytes;
    }

    /// <summary>
    /// Decodes a byte array containing a Windows Security Identifier (SID) to its string representation.
    /// </summary>
    /// <param name="bytes">The raw SID bytes.</param>
    /// <returns>The SID string (e.g., <c>S-1-5-21-...</c>).</returns>
    public static object? DecoderObjectSID(byte[] bytes)
    {
        try
        {
            return SidToString(bytes);
        }
        catch
        {
            return Convert.ToBase64String(bytes);
        }
    }

    /// <summary>
    /// Converts a binary SID to its string form.
    /// </summary>
    /// <remarks>
    /// Implemented against the SID wire format rather than <c>System.Security.Principal.SecurityIdentifier</c>,
    /// which is Windows-only and would throw on Linux hosts. The layout is one revision byte, one
    /// sub-authority count byte, a 6-byte big-endian identifier authority, then that many
    /// little-endian 32-bit sub-authorities. An identifier authority that does not fit in 32 bits
    /// is rendered as hexadecimal, as Windows renders it. Bytes after the SID are ignored.
    /// </remarks>
    /// <param name="bytes">The raw SID bytes.</param>
    /// <returns>The SID string (e.g., <c>S-1-5-21-...</c>).</returns>
    /// <exception cref="ArgumentException">Thrown when the buffer is not a well-formed SID.</exception>
    internal static string SidToString(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < SidHeaderLength)
            throw new ArgumentException("A SID must be at least 8 bytes long.", nameof(bytes));

        byte revision = bytes[0];
        int subAuthorityCount = bytes[1];

        if (subAuthorityCount > SidMaximumSubAuthorityCount)
            throw new ArgumentException("A SID may not declare more than 15 sub-authorities.", nameof(bytes));

        if (bytes.Length < SidHeaderLength + (subAuthorityCount * SidSubAuthorityLength))
            throw new ArgumentException("The buffer is shorter than its sub-authority count requires.", nameof(bytes));

        ulong identifierAuthority = 0;
        for (int index = 2; index < SidHeaderLength; index++)
            identifierAuthority = (identifierAuthority << 8) | bytes[index];

        StringBuilder builder = new StringBuilder();
        builder.Append("S-").Append(revision).Append('-');

        if (identifierAuthority > uint.MaxValue)
            builder.Append("0x").Append(identifierAuthority.ToString("x12", CultureInfo.InvariantCulture));
        else
            builder.Append(identifierAuthority.ToString(CultureInfo.InvariantCulture));

        for (int index = 0; index < subAuthorityCount; index++)
        {
            uint subAuthority = BinaryPrimitives.ReadUInt32LittleEndian(
                bytes.Slice(SidHeaderLength + (index * SidSubAuthorityLength)));

            builder.Append('-').Append(subAuthority.ToString(CultureInfo.InvariantCulture));
        }

        return builder.ToString();
    }

    /// <summary>
    /// Decodes a byte array containing a GUID to its string representation.
    /// </summary>
    /// <param name="bytes">The raw GUID bytes (16 bytes).</param>
    /// <returns>The GUID string.</returns>
    public static object? DecoderObjectGUID(byte[] bytes)
    {
        try
        {
            return new Guid(bytes).ToString();
        }
        catch
        {
            return Convert.ToBase64String(bytes);
        }
    }

    /// <summary>
    /// Encodes a GUID string to the byte array format used by Active Directory for objectGUID searches.
    /// </summary>
    /// <param name="guidString">The GUID string to encode.</param>
    /// <returns>The byte array representation of the GUID.</returns>
    public static byte[] EncoderObjectGUID(string guidString)
    {
        return Guid.Parse(guidString).ToByteArray();
    }

    /// <summary>
    /// Encodes a SID string (e.g., <c>S-1-5-21-...</c>) to the byte array format used by Active Directory.
    /// </summary>
    /// <param name="sidString">The SID string to encode.</param>
    /// <returns>The byte array representation of the SID.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="sidString"/> is not a well-formed SID.</exception>
    public static byte[] EncoderObjectSID(string sidString)
    {
        // Implemented against the SID wire format rather than SecurityIdentifier, which is
        // Windows-only and would throw on Linux hosts. See SidToString for the layout.
        string[] parts = sidString.Split('-');

        if (parts.Length < 3 || !string.Equals(parts[0], "S", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"'{sidString}' is not a valid SID.", nameof(sidString));

        int subAuthorityCount = parts.Length - 3;

        if (subAuthorityCount > SidMaximumSubAuthorityCount)
            throw new ArgumentException("A SID may not declare more than 15 sub-authorities.", nameof(sidString));

        if (!byte.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out byte revision))
            throw new ArgumentException($"'{sidString}' has a non-numeric revision.", nameof(sidString));

        string authorityText = parts[2];
        bool authorityIsHex = authorityText.StartsWith("0x", StringComparison.OrdinalIgnoreCase);

        bool authorityParsed = authorityIsHex
            ? ulong.TryParse(authorityText.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ulong parsedAuthority)
            : ulong.TryParse(authorityText, NumberStyles.None, CultureInfo.InvariantCulture, out parsedAuthority);

        if (!authorityParsed || parsedAuthority > 0xFFFFFFFFFFFFUL)
            throw new ArgumentException($"'{sidString}' has an invalid identifier authority.", nameof(sidString));

        byte[] bytes = new byte[SidHeaderLength + (subAuthorityCount * SidSubAuthorityLength)];
        bytes[0] = revision;
        bytes[1] = (byte)subAuthorityCount;

        // Identifier authority: 6 bytes, big-endian.
        for (int index = 0; index < 6; index++)
            bytes[2 + index] = (byte)(parsedAuthority >> (8 * (5 - index)));

        for (int index = 0; index < subAuthorityCount; index++)
        {
            if (!uint.TryParse(parts[3 + index], NumberStyles.None, CultureInfo.InvariantCulture, out uint subAuthority))
                throw new ArgumentException($"'{sidString}' has a non-numeric sub-authority.", nameof(sidString));

            BinaryPrimitives.WriteUInt32LittleEndian(
                bytes.AsSpan(SidHeaderLength + (index * SidSubAuthorityLength)), subAuthority);
        }

        return bytes;
    }

    /// <summary>
    /// Encodes a Unicode string to a UTF-8 byte array for LDAP attribute writes.
    /// </summary>
    /// <param name="value">The string value to encode.</param>
    /// <returns>The UTF-8 byte array.</returns>
    public static byte[] EncoderUnicode(string value)
    {
        return Encoding.UTF8.GetBytes(value);
    }

    /// <summary>
    /// Encodes a boolean value to the string format expected by Active Directory.
    /// </summary>
    /// <param name="value">The boolean value to encode.</param>
    /// <returns>The UTF-8 byte array of <c>"TRUE"</c> or <c>"FALSE"</c>.</returns>
    public static byte[] EncoderBoolean(bool value)
    {
        return Encoding.UTF8.GetBytes(value ? "TRUE" : "FALSE");
    }

    /// <summary>
    /// Encodes an integer value to the string format expected by Active Directory.
    /// </summary>
    /// <param name="value">The integer value to encode.</param>
    /// <returns>The UTF-8 byte array of the integer string.</returns>
    public static byte[] EncoderInteger(int value)
    {
        return Encoding.UTF8.GetBytes(value.ToString());
    }

    #endregion
}
