# PenguinConverters.Syntra.Provider.DevOps.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.DevOps.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.DevOps](../assemblies/PenguinConverters.Syntra.Provider.DevOps.md)  
Source: [Provider.DevOps/Source/Configuration.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.DevOps/Source/Configuration.cs#L10)

Configuration settings for the Azure DevOps source provider. Defines Azure DevOps REST API connection parameters.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Properties

| Name | Description |
|---|---|
| [Organization](#organization) | Gets or sets the Azure DevOps organization name. |
| [PAT](#pat) | Gets or sets the Personal Access Token (PAT) for authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [Project](#project) | Gets or sets the Azure DevOps project name. |

<a id="organization"></a>

### Organization

Gets or sets the Azure DevOps organization name.

```csharp
public string? Organization { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

contoso

Source: [Provider.DevOps/Source/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.DevOps/Source/Configuration.cs#L18)

<a id="pat"></a>

### PAT

Gets or sets the Personal Access Token (PAT) for authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? PAT { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.DevOps/Source/Configuration.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.DevOps/Source/Configuration.cs#L31)

<a id="project"></a>

### Project

Gets or sets the Azure DevOps project name.

```csharp
public string? Project { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

Identity

Source: [Provider.DevOps/Source/Configuration.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.DevOps/Source/Configuration.cs#L24)
