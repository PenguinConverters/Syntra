# PenguinConverters.Keyra.KeyFileRefusal enum

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Why [`KeyFileBuilder.Write`](KeyFileBuilder.md#write-system-string-system-boolean) refused to write a key file.

```csharp
public enum KeyFileRefusal
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="weakchain"></a>`WeakChain` | `0` | No password and no Windows principal, without [`KeyFileBuilder.AllowWeakChain`](KeyFileBuilder.md#allowweakchain). |
| <a id="windowsprotection"></a>`WindowsProtection` | `1` | The Windows protection policy refuses the principals (a key any account on this machine opens with nothing typed). |
| <a id="emptypassword"></a>`EmptyPassword` | `2` | A password of the chain is empty. |
| <a id="windowsmemberunavailable"></a>`WindowsMemberUnavailable` | `3` | No DPAPI-NG authenticator beside the SDK, or this is not Windows. |
| <a id="windowsmembernotprincipalbound"></a>`WindowsMemberNotPrincipalBound` | `4` | The Windows member found cannot be bound to principals. |
| <a id="memberfailed"></a>`MemberFailed` | `5` | A chain member failed; [`KeyFileException.MemberWarning`](KeyFileException.md#memberwarning) holds its last warning, if any. |
| <a id="thresholdrefused"></a>`ThresholdRefused` | `6` | The threshold is out of the engine's range; the message says how. |
| <a id="enginerefused"></a>`EngineRefused` | `7` | The engine refused to write the key package for another reason; the message is its own. |
| <a id="dataleakageprevention"></a>`DataLeakagePrevention` | `8` | The data leakage prevention policy refused the chain (#1094); the message names the policy. |
