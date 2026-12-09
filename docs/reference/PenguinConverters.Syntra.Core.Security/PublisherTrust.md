# PenguinConverters.Syntra.Core.Security.PublisherTrust enum

Namespace: [PenguinConverters.Syntra.Core.Security](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Security/PublisherTrust.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Security/PublisherTrust.cs#L6)

What could be established about who produced a file.

```csharp
public enum PublisherTrust
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="unsigned"></a>`Unsigned` | `0` | The file carries no Authenticode signature. |
| <a id="untrusted"></a>`Untrusted` | `1` | The file is signed, and the signature is valid and chains to a trusted root, but the publisher is not the one expected. |
| <a id="trusted"></a>`Trusted` | `2` | The file is signed by the expected publisher, and the signature is valid. |
| <a id="invalid"></a>`Invalid` | `3` | The file is signed, but the signature does not verify - it is invalid, expired without a timestamp, revoked, or the file has been altered since it was signed. |
| <a id="notverifiable"></a>`NotVerifiable` | `4` | Nothing could be established. Authenticode is a Windows facility, so this is the answer everywhere else, and it is not a statement about the file. |
