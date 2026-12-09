# PenguinConverters.Syntra.Provider.EntraID namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Provider](Provider.md "PenguinConverters.Syntra.Provider.EntraID.Provider") | class | [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md) | Entra ID (Azure AD) source provider that retrieves entities via the Microsoft Graph API. Supports full synchronization by fetching all objects from the configured endpoint, and delta synchronization using Graph delta tokens. When a level below the endpoint is configured, the provider streams the objects of that level - group members, application owners - instead of the objects the endpoint returns, each with what the object it hangs off declared. |
| [ProviderBuilder](ProviderBuilder.md "PenguinConverters.Syntra.Provider.EntraID.ProviderBuilder") | class | [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md) | Builds an Entra ID [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance with a Microsoft Graph client, credentials, and delta token state. |
