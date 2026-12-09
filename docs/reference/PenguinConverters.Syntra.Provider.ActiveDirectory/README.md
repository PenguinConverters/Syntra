# PenguinConverters.Syntra.Provider.ActiveDirectory namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Provider](Provider.md "PenguinConverters.Syntra.Provider.ActiveDirectory.Provider") | class | [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md) | Active Directory source provider that retrieves entities via LDAP. Supports full synchronization with configurable search filters and delta synchronization using USN change tracking: a stored watermark, and nothing else, decides whether a run is a delta or a full pass. When a level below the objects is configured, the provider streams the values of that attribute instead of the objects, sourcing their changes from value-level replication metadata. |
| [ProviderBuilder](ProviderBuilder.md "PenguinConverters.Syntra.Provider.ActiveDirectory.ProviderBuilder") | class | [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md) | Builds an Active Directory [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance with LDAP connection configuration, credentials, and synchronization state. |
