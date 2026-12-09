# PenguinConverters.Syntra.Provider.RESTful.Authentication namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [AuthenticationFactory](AuthenticationFactory.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.AuthenticationFactory") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Builds the Kiota authentication provider a configuration describes. |
| [AuthenticationHandler](AuthenticationHandler.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.AuthenticationHandler") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Applies a Kiota authentication provider to every request leaving the pipeline. |
| [DiscloseSecret](DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | delegate | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Discloses a configured secret, whether it is stored as plaintext or as Keyra ciphertext. |
| [EndpointAccessTokenProvider](EndpointAccessTokenProvider.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.EndpointAccessTokenProvider") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Negotiates a token with a token or login endpoint and caches it until it expires. |
| [StaticAccessTokenProvider](StaticAccessTokenProvider.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.StaticAccessTokenProvider") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Issues a token that was configured rather than negotiated, for an API whose credential is a long-lived personal or service token. |
| [TokenAuthenticationProvider](TokenAuthenticationProvider.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.TokenAuthenticationProvider") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Presents a token under a configurable scheme and header. |
