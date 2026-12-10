# PenguinConverters.Syntra.ActiveDirectory.SchemaProvider class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/SchemaProvider.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L21)

Reads the attribute definitions of the Active Directory schema and turns them into decoders that cast the bytes of an attribute to the .NET type and shape the schema declares.

```csharp
public class SchemaProvider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → SchemaProvider  

## Remarks

A decoder receives every value of one attribute and returns what is surfaced for it: a scalar for an attribute the schema declares single-valued, an array for one it declares multi-valued, whatever number of values an object happens to hold. A decoder registered for an attribute name on [`Connection.DecodersByName`](Connection.md#decodersbyname) replaces the one derived here.

## Constructors

| Name | Description |
|---|---|
| [SchemaProvider(Connection, ILogger)](#ctor-penguinconverters-syntra-activedirectory-connection-microsoft-extensions-logging-ilogger) | Initializes a new instance of the [`SchemaProvider`](SchemaProvider.md) class. |

<a id="ctor-penguinconverters-syntra-activedirectory-connection-microsoft-extensions-logging-ilogger"></a>

### SchemaProvider(Connection, ILogger)

Initializes a new instance of the [`SchemaProvider`](SchemaProvider.md) class.

```csharp
public SchemaProvider(Connection connection, ILogger? logger = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [Connection](Connection.md "PenguinConverters.Syntra.ActiveDirectory.Connection") | The LDAP connection to use for schema queries. |
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")? | The logger instance. |

Source: [ActiveDirectory/SchemaProvider.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L94)

## Methods

| Name | Description |
|---|---|
| [Array(Func&lt;byte\[\], object&gt;)](#array-system-func-system-byte-system-object) | Builds a decoder that surfaces every value of an attribute as an array, whatever their number. |
| [CreateDecoder(AttributeSchema, AttributeOverride)](#createdecoder-penguinconverters-syntra-activedirectory-attributeschema-penguinconverters-syntra-activedirectory-attributeoverride) | Applies an override to the decoder of an attribute. |
| [CreateDecoder(AttributeType, bool)](#createdecoder-penguinconverters-syntra-activedirectory-attributetype-system-boolean) | Builds the decoder of an attribute from its representation and shape. |
| [CreateDecoders(IEnumerable&lt;AttributeSchema&gt;)](#createdecoders-system-collections-generic-ienumerable-penguinconverters-syntra-activedirectory-attributeschema) | Builds one decoder per attribute definition. |
| [DecodeDefault(byte\[\]\[\])](#decodedefault-system-byte) | Decodes an attribute the schema says nothing about: each value becomes text when its bytes are well-formed UTF-8 and Base64 otherwise, surfaced as a scalar for one value and as an array for several. |
| [DecoderBase64(byte\[\])](#decoderbase64-system-byte) | Decodes a byte array to Base64 text, which survives every serialization a value passes through. |
| [DecoderBoolean(byte\[\])](#decoderboolean-system-byte) | Decodes a byte array to a boolean value. |
| [DecoderDateTime(byte\[\])](#decoderdatetime-system-byte) | Decodes a byte array to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) from generalized time format. |
| [DecoderFileTime(byte\[\])](#decoderfiletime-system-byte) | Decodes a byte array holding a 64-bit file time, as `lastLogonTimestamp`, `pwdLastSet` and `accountExpires` do, to a UTC [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime). |
| [DecoderInteger(byte\[\])](#decoderinteger-system-byte) | Decodes a byte array to a 32-bit integer. |
| [DecoderLargeInteger(byte\[\])](#decoderlargeinteger-system-byte) | Decodes a byte array to a 64-bit integer (large integer). |
| [DecoderObjectGUID(byte\[\])](#decoderobjectguid-system-byte) | Decodes a byte array containing a GUID to its string representation. |
| [DecoderObjectSID(byte\[\])](#decoderobjectsid-system-byte) | Decodes a byte array containing a Windows Security Identifier (SID) to its string representation. |
| [DecoderOctetString(byte\[\])](#decoderoctetstring-system-byte) | Decodes a byte array as a raw octet string (returns the byte array as-is). |
| [DecoderUnicode(byte\[\])](#decoderunicode-system-byte) | Decodes a byte array to a Unicode string. |
| [EncoderBoolean(bool)](#encoderboolean-system-boolean) | Encodes a boolean value to the string format expected by Active Directory. |
| [EncoderInteger(int)](#encoderinteger-system-int32) | Encodes an integer value to the string format expected by Active Directory. |
| [EncoderObjectGUID(string)](#encoderobjectguid-system-string) | Encodes a GUID string to the byte array format used by Active Directory for objectGUID searches. |
| [EncoderObjectSID(string)](#encoderobjectsid-system-string) | Encodes a SID string (e.g., `S-1-5-21-...`) to the byte array format used by Active Directory. |
| [EncoderUnicode(string)](#encoderunicode-system-string) | Encodes a Unicode string to a UTF-8 byte array for LDAP attribute writes. |
| [Flatten(Func&lt;byte\[\]\[\], object&gt;)](#flatten-system-func-system-byte-system-object) | Wraps a decoder so that it surfaces only the first element of what the decoder returns. |
| [GetAttributesAsync(CancellationToken)](#getattributesasync-system-threading-cancellationtoken) | Asynchronously reads every attribute definition of the directory schema. |
| [GetDecodersAsync(CancellationToken)](#getdecodersasync-system-threading-cancellationtoken) | Asynchronously reads the directory schema and builds one decoder per attribute, casting to the type and shape the schema declares. |
| [GetElementDecoder(AttributeType)](#getelementdecoder-penguinconverters-syntra-activedirectory-attributetype) | Returns the function that casts a single value to a representation. |
| [GetObjectTypeNamesAsync(CancellationToken)](#getobjecttypenamesasync-system-threading-cancellationtoken) | Asynchronously reads the names of the GUIDs an access control entry limits its rights by: the `schemaIDGUID` of every class and attribute, by LDAP display name, and the `rightsGuid` of every extended right, property set and validated write, by common name. Any account that may read the directory can read both. |
| [MapType(string, int)](#maptype-system-string-system-int32) | Maps an attribute syntax and its refining `oMSyntax` to the representation its values are cast to. |
| [Scalar(Func&lt;byte\[\], object&gt;)](#scalar-system-func-system-byte-system-object) | Builds a decoder that surfaces the first value of an attribute as a scalar. |

<a id="array-system-func-system-byte-system-object"></a>

### Array(Func&lt;byte\[\], object&gt;)

Builds a decoder that surfaces every value of an attribute as an array, whatever their number.

```csharp
public static Func<byte[][], object?> Array(Func<byte[], object?> element)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The function casting one value. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - A decoder returning an `object[]` with one cast element per value.

Source: [ActiveDirectory/SchemaProvider.cs line 350](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L350)

<a id="createdecoder-penguinconverters-syntra-activedirectory-attributeschema-penguinconverters-syntra-activedirectory-attributeoverride"></a>

### CreateDecoder(AttributeSchema, AttributeOverride)

Applies an override to the decoder of an attribute.

```csharp
public static Func<byte[][], object?> CreateDecoder(AttributeSchema? schema, AttributeOverride attributeOverride)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `schema` | [AttributeSchema](AttributeSchema.md "PenguinConverters.Syntra.ActiveDirectory.AttributeSchema")? | The definition the schema declares for the attribute, or `null` when it declares none. |
| `attributeOverride` | [AttributeOverride](AttributeOverride.md "PenguinConverters.Syntra.ActiveDirectory.AttributeOverride") | The override to apply. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - The decoder honouring the override, falling back to the schema for what it leaves unset.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | Thrown when the override names an unknown [`AttributeType`](AttributeType.md). |

Source: [ActiveDirectory/SchemaProvider.cs line 391](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L391)

<a id="createdecoder-penguinconverters-syntra-activedirectory-attributetype-system-boolean"></a>

### CreateDecoder(AttributeType, bool)

Builds the decoder of an attribute from its representation and shape.

```csharp
public static Func<byte[][], object?> CreateDecoder(AttributeType type, bool singleValued)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [AttributeType](AttributeType.md "PenguinConverters.Syntra.ActiveDirectory.AttributeType") | The representation each value is cast to. |
| `singleValued` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to surface the first value as a scalar; `false` to surface every value as an array. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - The decoder.

Source: [ActiveDirectory/SchemaProvider.cs line 326](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L326)

<a id="createdecoders-system-collections-generic-ienumerable-penguinconverters-syntra-activedirectory-attributeschema"></a>

### CreateDecoders(IEnumerable&lt;AttributeSchema&gt;)

Builds one decoder per attribute definition.

```csharp
public static Dictionary<string, Func<byte[][], object?>> CreateDecoders(IEnumerable<AttributeSchema> attributes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributes` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[AttributeSchema](AttributeSchema.md "PenguinConverters.Syntra.ActiveDirectory.AttributeSchema")&gt; | The attribute definitions. |

**Returns:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; - A dictionary mapping attribute names (case-insensitive) to decoder functions.

Source: [ActiveDirectory/SchemaProvider.cs line 260](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L260)

<a id="decodedefault-system-byte"></a>

### DecodeDefault(byte\[\]\[\])

Decodes an attribute the schema says nothing about: each value becomes text when its bytes are well-formed UTF-8 and Base64 otherwise, surfaced as a scalar for one value and as an array for several.

```csharp
public static object? DecodeDefault(byte[][] values)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `values` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][] | Every value of the attribute. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The decoded value or values, or `null` when the attribute holds none.

Source: [ActiveDirectory/SchemaProvider.cs line 419](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L419)

<a id="decoderbase64-system-byte"></a>

### DecoderBase64(byte\[\])

Decodes a byte array to Base64 text, which survives every serialization a value passes through.

```csharp
public static object? DecoderBase64(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The Base64 text.

Source: [ActiveDirectory/SchemaProvider.cs line 541](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L541)

<a id="decoderboolean-system-byte"></a>

### DecoderBoolean(byte\[\])

Decodes a byte array to a boolean value.

```csharp
public static object? DecoderBoolean(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - A boolean value.

Source: [ActiveDirectory/SchemaProvider.cs line 478](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L478)

<a id="decoderdatetime-system-byte"></a>

### DecoderDateTime(byte\[\])

Decodes a byte array to a [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime) from generalized time format.

```csharp
public static object? DecoderDateTime(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - A DateTime value, or `null` if parsing fails.

Source: [ActiveDirectory/SchemaProvider.cs line 551](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L551)

<a id="decoderfiletime-system-byte"></a>

### DecoderFileTime(byte\[\])

Decodes a byte array holding a 64-bit file time, as `lastLogonTimestamp`, `pwdLastSet` and `accountExpires` do, to a UTC [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime).

```csharp
public static object? DecoderFileTime(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The point in time, or `null` for `0` and for the largest value, both of which the directory uses to mean never.

Source: [ActiveDirectory/SchemaProvider.cs line 515](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L515)

<a id="decoderinteger-system-byte"></a>

### DecoderInteger(byte\[\])

Decodes a byte array to a 32-bit integer.

```csharp
public static object? DecoderInteger(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - An integer value, or the text itself when it is not a 32-bit number.

Source: [ActiveDirectory/SchemaProvider.cs line 489](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L489)

<a id="decoderlargeinteger-system-byte"></a>

### DecoderLargeInteger(byte\[\])

Decodes a byte array to a 64-bit integer (large integer).

```csharp
public static object? DecoderLargeInteger(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - A long value, or the text itself when it is not a 64-bit number.

Source: [ActiveDirectory/SchemaProvider.cs line 500](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L500)

<a id="decoderobjectguid-system-byte"></a>

### DecoderObjectGUID(byte\[\])

Decodes a byte array containing a GUID to its string representation.

```csharp
public static object? DecoderObjectGUID(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw GUID bytes (16 bytes). |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The GUID string.

Source: [ActiveDirectory/SchemaProvider.cs line 662](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L662)

<a id="decoderobjectsid-system-byte"></a>

### DecoderObjectSID(byte\[\])

Decodes a byte array containing a Windows Security Identifier (SID) to its string representation.

```csharp
public static object? DecoderObjectSID(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw SID bytes. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The SID string (e.g., `S-1-5-21-...`).

Source: [ActiveDirectory/SchemaProvider.cs line 595](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L595)

<a id="decoderoctetstring-system-byte"></a>

### DecoderOctetString(byte\[\])

Decodes a byte array as a raw octet string (returns the byte array as-is).

```csharp
public static object? DecoderOctetString(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The byte array.

Source: [ActiveDirectory/SchemaProvider.cs line 585](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L585)

<a id="decoderunicode-system-byte"></a>

### DecoderUnicode(byte\[\])

Decodes a byte array to a Unicode string.

```csharp
public static object? DecoderUnicode(byte[] bytes)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `bytes` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The raw attribute value. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - A string value.

Source: [ActiveDirectory/SchemaProvider.cs line 575](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L575)

<a id="encoderboolean-system-boolean"></a>

### EncoderBoolean(bool)

Encodes a boolean value to the string format expected by Active Directory.

```csharp
public static byte[] EncoderBoolean(bool value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | The boolean value to encode. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The UTF-8 byte array of `"TRUE"` or `"FALSE"`.

Source: [ActiveDirectory/SchemaProvider.cs line 752](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L752)

<a id="encoderinteger-system-int32"></a>

### EncoderInteger(int)

Encodes an integer value to the string format expected by Active Directory.

```csharp
public static byte[] EncoderInteger(int value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The integer value to encode. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The UTF-8 byte array of the integer string.

Source: [ActiveDirectory/SchemaProvider.cs line 762](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L762)

<a id="encoderobjectguid-system-string"></a>

### EncoderObjectGUID(string)

Encodes a GUID string to the byte array format used by Active Directory for objectGUID searches.

```csharp
public static byte[] EncoderObjectGUID(string guidString)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `guidString` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The GUID string to encode. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The byte array representation of the GUID.

Source: [ActiveDirectory/SchemaProvider.cs line 679](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L679)

<a id="encoderobjectsid-system-string"></a>

### EncoderObjectSID(string)

Encodes a SID string (e.g., `S-1-5-21-...`) to the byte array format used by Active Directory.

```csharp
public static byte[] EncoderObjectSID(string sidString)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `sidString` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The SID string to encode. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The byte array representation of the SID.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | Thrown when `sidString` is not a well-formed SID. |

Source: [ActiveDirectory/SchemaProvider.cs line 690](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L690)

<a id="encoderunicode-system-string"></a>

### EncoderUnicode(string)

Encodes a Unicode string to a UTF-8 byte array for LDAP attribute writes.

```csharp
public static byte[] EncoderUnicode(string value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The string value to encode. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The UTF-8 byte array.

Source: [ActiveDirectory/SchemaProvider.cs line 742](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L742)

<a id="flatten-system-func-system-byte-system-object"></a>

### Flatten(Func&lt;byte\[\]\[\], object&gt;)

Wraps a decoder so that it surfaces only the first element of what the decoder returns.

```csharp
public static Func<byte[][], object?> Flatten(Func<byte[][], object?> decoder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decoder` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The decoder to flatten. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - A decoder returning a scalar.

Source: [ActiveDirectory/SchemaProvider.cs line 372](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L372)

<a id="getattributesasync-system-threading-cancellationtoken"></a>

### GetAttributesAsync(CancellationToken)

Asynchronously reads every attribute definition of the directory schema.

```csharp
public Task<Dictionary<string, AttributeSchema>> GetAttributesAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the schema query. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [AttributeSchema](AttributeSchema.md "PenguinConverters.Syntra.ActiveDirectory.AttributeSchema")&gt;&gt; - The attribute definitions keyed by LDAP display name, compared without regard to case.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the server does not name a schema partition. |
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the schema cannot be read. |

Source: [ActiveDirectory/SchemaProvider.cs line 111](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L111)

<a id="getdecodersasync-system-threading-cancellationtoken"></a>

### GetDecodersAsync(CancellationToken)

Asynchronously reads the directory schema and builds one decoder per attribute, casting to the type and shape the schema declares.

```csharp
public Task<Dictionary<string, Func<byte[][], object?>>> GetDecodersAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the schema query. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;&gt; - A dictionary mapping attribute names (case-insensitive) to decoder functions.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the server does not name a schema partition. |
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the schema cannot be read. |

Source: [ActiveDirectory/SchemaProvider.cs line 247](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L247)

<a id="getelementdecoder-penguinconverters-syntra-activedirectory-attributetype"></a>

### GetElementDecoder(AttributeType)

Returns the function that casts a single value to a representation.

```csharp
public static Func<byte[], object?> GetElementDecoder(AttributeType type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `type` | [AttributeType](AttributeType.md "PenguinConverters.Syntra.ActiveDirectory.AttributeType") | The representation to cast to. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - The function casting one value.

Source: [ActiveDirectory/SchemaProvider.cs line 301](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L301)

<a id="getobjecttypenamesasync-system-threading-cancellationtoken"></a>

### GetObjectTypeNamesAsync(CancellationToken)

Asynchronously reads the names of the GUIDs an access control entry limits its rights by: the `schemaIDGUID` of every class and attribute, by LDAP display name, and the `rightsGuid` of every extended right, property set and validated write, by common name. Any account that may read the directory can read both.

```csharp
public Task<Dictionary<Guid, string>> GetObjectTypeNamesAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the queries. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt; - The names keyed by GUID.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the schema or the extended rights cannot be read. |

Source: [ActiveDirectory/SchemaProvider.cs line 167](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L167)

<a id="maptype-system-string-system-int32"></a>

### MapType(string, int)

Maps an attribute syntax and its refining `oMSyntax` to the representation its values are cast to.

```csharp
public static AttributeType MapType(string? attributeSyntax, int omSyntax)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributeSyntax` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The `attributeSyntax` object identifier. |
| `omSyntax` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The `oMSyntax` number. |

**Returns:** [AttributeType](AttributeType.md "PenguinConverters.Syntra.ActiveDirectory.AttributeType") - The representation; [`AttributeType.String`](AttributeType.md#string) for every syntax that is textual on the wire.

Source: [ActiveDirectory/SchemaProvider.cs line 281](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L281)

<a id="scalar-system-func-system-byte-system-object"></a>

### Scalar(Func&lt;byte\[\], object&gt;)

Builds a decoder that surfaces the first value of an attribute as a scalar.

```csharp
public static Func<byte[][], object?> Scalar(Func<byte[], object?> element)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `element` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The function casting one value. |

**Returns:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; - A decoder returning the cast first value, or `null` when the attribute holds none.

Source: [ActiveDirectory/SchemaProvider.cs line 338](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/SchemaProvider.cs#L338)
