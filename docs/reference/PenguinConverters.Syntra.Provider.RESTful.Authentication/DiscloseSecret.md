# PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret delegate

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Authentication](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Authentication/DiscloseSecret.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Authentication/DiscloseSecret.cs#L19)

Discloses a configured secret, whether it is stored as plaintext or as Keyra ciphertext.

```csharp
public delegate bool DiscloseSecret(Secret? secret, out char[] plaintext);
```

Implements: [ICloneable](https://learn.microsoft.com/dotnet/api/system.icloneable "System.ICloneable"), [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

## Remarks

The builder binds this to the disclosure helper the provider inherits, so that anything needing a credential - a token provider, a proxy, a connector's own authentication code - gets one without being handed the vault key itself.

**Parameters**

| Name | Type | Description |
|---|---|---|
| `secret` | [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")? | The configured secret, or `null` if the setting was omitted. |
| `plaintext` | [char](https://learn.microsoft.com/dotnet/api/system.char "System.Char")[] | When this delegate returns `true`, the disclosed characters. The caller owns the array and should clear it once the credential has been used. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` if the value was disclosed; otherwise, `false`.
