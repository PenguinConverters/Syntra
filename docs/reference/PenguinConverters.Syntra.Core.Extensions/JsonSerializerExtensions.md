# PenguinConverters.Syntra.Core.Extensions.JsonSerializerExtensions class

Namespace: [PenguinConverters.Syntra.Core.Extensions](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Extensions/JsonSerializerExtensions.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Extensions/JsonSerializerExtensions.cs#L10)

Provides reusable [`JsonSerializerOptions`](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) and helper methods for consistent JSON serialization across the Syntra framework.

```csharp
public static class JsonSerializerExtensions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → JsonSerializerExtensions  

## Methods

| Name | Description |
|---|---|
| [Deserialize(byte\[\], Type)](#deserialize-system-byte-system-type) | Deserializes a byte array to the specified type using the default Syntra options. |
| [Deserialize&lt;T&gt;(byte\[\])](#deserialize-1-system-byte) | Deserializes a byte array to the specified type using the default Syntra options. |
| [GetDefaultOptions()](#getdefaultoptions) | Gets the default [`JsonSerializerOptions`](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) used throughout the Syntra framework. Configured with case-insensitive property matching, string enum conversion, and number-from-string reading. |
| [Serialize&lt;T&gt;(T)](#serialize-1-0) | Serializes an object to a UTF-8 encoded byte array using the default Syntra options. |

<a id="deserialize-system-byte-system-type"></a>

### Deserialize(byte\[\], Type)

Deserializes a byte array to the specified type using the default Syntra options.

```csharp
public static object? Deserialize(byte[] data, Type type)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `data` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The UTF-8 encoded JSON bytes. |
| `type` | [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type") | The target type. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - The deserialized object, or `null` if deserialization fails.

Source: [Core/Extensions/JsonSerializerExtensions.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Extensions/JsonSerializerExtensions.cs#L45)

<a id="deserialize-1-system-byte"></a>

### Deserialize&lt;T&gt;(byte\[\])

Deserializes a byte array to the specified type using the default Syntra options.

```csharp
public static T? Deserialize<T>(byte[] data)
```

**Type parameters**

| Name | Description |
|---|---|
| `T` | The target type. |

**Parameters**

| Name | Type | Description |
|---|---|---|
| `data` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The UTF-8 encoded JSON bytes. |

**Returns:** T? - The deserialized object, or `null` if deserialization fails.

Source: [Core/Extensions/JsonSerializerExtensions.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Extensions/JsonSerializerExtensions.cs#L34)

<a id="getdefaultoptions"></a>

### GetDefaultOptions()

Gets the default [`JsonSerializerOptions`](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions) used throughout the Syntra framework. Configured with case-insensitive property matching, string enum conversion, and number-from-string reading.

```csharp
public static JsonSerializerOptions GetDefaultOptions()
```

**Returns:** [JsonSerializerOptions](https://learn.microsoft.com/dotnet/api/system.text.json.jsonserializeroptions "System.Text.Json.JsonSerializerOptions") - The default options instance.

Source: [Core/Extensions/JsonSerializerExtensions.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Extensions/JsonSerializerExtensions.cs#L26)

<a id="serialize-1-0"></a>

### Serialize&lt;T&gt;(T)

Serializes an object to a UTF-8 encoded byte array using the default Syntra options.

```csharp
public static byte[] Serialize<T>(T value)
```

**Type parameters**

| Name | Description |
|---|---|
| `T` | The source type. |

**Parameters**

| Name | Type | Description |
|---|---|---|
| `value` | T | The object to serialize. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The serialized UTF-8 JSON bytes.

Source: [Core/Extensions/JsonSerializerExtensions.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Core/Extensions/JsonSerializerExtensions.cs#L56)
