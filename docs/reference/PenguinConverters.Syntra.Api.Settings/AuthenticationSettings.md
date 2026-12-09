# PenguinConverters.Syntra.Api.Settings.AuthenticationSettings class

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/AuthenticationSettings.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L6)

Settings of how a caller authenticates to the API.

```csharp
public sealed class AuthenticationSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AuthenticationSettings  

## Fields

| Name | Description |
|---|---|
| [EntraSectionName](#entrasectionname) | Name of the configuration section holding the Microsoft Entra ID registration of the API. |
| [SectionName](#sectionname) | Name of the configuration section these settings are read from. |

<a id="entrasectionname"></a>

### EntraSectionName

Name of the configuration section holding the Microsoft Entra ID registration of the API.

```csharp
public const string EntraSectionName = "Authentication:Entra"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/AuthenticationSettings.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L18)

<a id="sectionname"></a>

### SectionName

Name of the configuration section these settings are read from.

```csharp
public const string SectionName = "Authentication"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/AuthenticationSettings.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L13)

## Properties

| Name | Description |
|---|---|
| [ApplicationRole](#applicationrole) | Gets or sets the application role a token issued for an application has to carry. |
| [Mode](#mode) | Gets or sets how a caller authenticates. |
| [Scope](#scope) | Gets or sets the delegated scope a token issued for a user has to carry. |

<a id="applicationrole"></a>

### ApplicationRole

Gets or sets the application role a token issued for an application has to carry.

```csharp
public string ApplicationRole { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/AuthenticationSettings.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L37)

<a id="mode"></a>

### Mode

Gets or sets how a caller authenticates.

```csharp
public AuthenticationMode Mode { get; set; }
```

**Type:** [AuthenticationMode](AuthenticationMode.md "PenguinConverters.Syntra.Api.Settings.AuthenticationMode")

Source: [Api/Settings/AuthenticationSettings.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L27)

<a id="scope"></a>

### Scope

Gets or sets the delegated scope a token issued for a user has to carry.

```csharp
public string Scope { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Settings/AuthenticationSettings.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationSettings.cs#L32)
