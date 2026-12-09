# PenguinConverters.Syntra.Provider.RESTful.Source namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [AuthenticationMode](AuthenticationMode.md "PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationMode") | enum | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Selects how requests are authenticated. |
| [AuthenticationSettings](AuthenticationSettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationSettings") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Credentials and the protocol they are presented with. |
| [Configuration](Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Describes one REST endpoint: where it is, how it is authenticated, how its response is shaped and how it is continued past the first page. |
| [JsonPath](JsonPath.md "PenguinConverters.Syntra.Provider.RESTful.Source.JsonPath") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Resolves a dotted path against a parsed JSON document, so that the shape of a response is configuration rather than code. |
| [PaginationMode](PaginationMode.md "PenguinConverters.Syntra.Provider.RESTful.Source.PaginationMode") | enum | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Selects how the next page of a collection is requested. |
| [PaginationSettings](PaginationSettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.PaginationSettings") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | How a collection response is continued past its first page. |
| [ProxySettings](ProxySettings.md "PenguinConverters.Syntra.Provider.RESTful.Source.ProxySettings") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | The forward proxy requests are routed through. |
| [RestClient](RestClient.md "PenguinConverters.Syntra.Provider.RESTful.Source.RestClient") | class | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Reads a REST collection page by page over an [`HttpClient`](https://learn.microsoft.com/dotnet/api/system.net.http.httpclient) carrying the Kiota middleware pipeline. |
| [RestPage](RestPage.md "PenguinConverters.Syntra.Provider.RESTful.Source.RestPage") | record | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | A single page of a REST collection response. |
| [TokenRequestFormat](TokenRequestFormat.md "PenguinConverters.Syntra.Provider.RESTful.Source.TokenRequestFormat") | enum | [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md) | Selects how the credentials of a token or login request are encoded. |
