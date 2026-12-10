# PenguinConverters.Syntra.ActiveDirectory.AttributeType enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/AttributeSchema.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/AttributeSchema.cs#L6)

Identifies the .NET representation an attribute value is cast to.

```csharp
public enum AttributeType
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="string"></a>`String` | `0` | UTF-8 text, surfaced as a [`string`](https://learn.microsoft.com/dotnet/api/system.string). |
| <a id="boolean"></a>`Boolean` | `1` | `TRUE` or `FALSE`, surfaced as a [`bool`](https://learn.microsoft.com/dotnet/api/system.boolean). |
| <a id="integer"></a>`Integer` | `2` | A 32-bit number, surfaced as an [`int`](https://learn.microsoft.com/dotnet/api/system.int32). |
| <a id="largeinteger"></a>`LargeInteger` | `3` | A 64-bit number, surfaced as a [`long`](https://learn.microsoft.com/dotnet/api/system.int64). |
| <a id="datetime"></a>`DateTime` | `4` | A generalized or UTC time, surfaced as a UTC [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime). |
| <a id="filetime"></a>`FileTime` | `5` | A 64-bit count of 100-nanosecond intervals since 1601, such as `lastLogonTimestamp`, surfaced as a UTC [`DateTime`](https://learn.microsoft.com/dotnet/api/system.datetime), or `null` for the values that mean never. |
| <a id="guid"></a>`Guid` | `6` | A 16-byte GUID, surfaced as its canonical text. |
| <a id="sid"></a>`Sid` | `7` | A binary security identifier, surfaced as its `S-1-…` text. |
| <a id="base64"></a>`Base64` | `8` | Arbitrary bytes, surfaced as Base64 text. |
| <a id="bytes"></a>`Bytes` | `9` | Arbitrary bytes, surfaced unchanged as a `byte[]`. |
