# PenguinConverters.Keyra.SecretAccessType enum

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

The type of secret access that was performed.

```csharp
public enum SecretAccessType
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="value"></a>`Value` | `0` | The main secret value was decrypted. |
| <a id="secretproperty"></a>`SecretProperty` | `1` | An encrypted secret property was decrypted. |
| <a id="secretfile"></a>`SecretFile` | `2` | An encrypted file attachment was decrypted. |
