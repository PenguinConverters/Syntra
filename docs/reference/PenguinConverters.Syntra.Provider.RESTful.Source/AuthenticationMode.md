# PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationMode enum

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/AuthenticationMode.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationMode.cs#L11)

Selects how requests are authenticated.

```csharp
public enum AuthenticationMode
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Remarks

A mode that does not fit an API is not a dead end: [`ProviderBuilder`](../PenguinConverters.Syntra.Provider.RESTful/ProviderBuilder.md) exposes both an override and a factory delegate that return an arbitrary Kiota authentication provider, so a connector can authenticate any way it needs to without reimplementing the request loop.

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | The API is anonymous and no credential is attached. |
| <a id="basic"></a>`Basic` | `1` | HTTP Basic authentication built from the configured username and password. |
| <a id="apikey"></a>`ApiKey` | `2` | A fixed key attached to every request, as a header or a query parameter. |
| <a id="token"></a>`Token` | `3` | A fixed token attached to every request under a configured scheme, `Bearer` by default. |
| <a id="clientcredentials"></a>`ClientCredentials` | `4` | An OAuth 2.0 client credentials grant exchanged for a token at the configured token endpoint and cached until it expires. |
| <a id="session"></a>`Session` | `5` | A session established by posting the configured credentials to a login endpoint. The token it answers with is cached, and the logout endpoint is called when the provider is disposed. |
