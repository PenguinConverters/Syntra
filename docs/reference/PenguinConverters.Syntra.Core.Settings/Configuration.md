# PenguinConverters.Syntra.Core.Settings.Configuration class

Namespace: [PenguinConverters.Syntra.Core.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Settings/Configuration.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L6)

Root configuration class for a Syntra synchronization job.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Properties

| Name | Description |
|---|---|
| [Certificate](#certificate) | Gets or sets the certificate settings for authentication. |
| [Delta](#delta) | Gets or sets a value indicating whether delta synchronization is enabled. When `false`, a full synchronization is performed. Defaults to `false`. |
| [Keyra](#keyra) | Gets or sets the Keyra vault key location used to disclose protected values in this configuration. Required only when a configuration actually carries a protected value. |
| [MaxDegreeOfParallelism](#maxdegreeofparallelism) | Gets or sets the maximum degree of parallelism for entity processing. Defaults to `1`. |
| [ObjectNamespace](#objectnamespace) | Gets or sets the name identifying this synchronization job to the host. |
| [Schedule](#schedule) | Gets or sets the CRON schedule expression for recurring synchronization. |
| [Source](#source) | Gets or sets the source connector configuration. |
| [Target](#target) | Gets or sets the target connector configuration. |

<a id="certificate"></a>

### Certificate

Gets or sets the certificate settings for authentication.

```csharp
public CertificateSettings? Certificate { get; set; }
```

**Type:** [CertificateSettings](CertificateSettings.md "PenguinConverters.Syntra.Core.Settings.CertificateSettings")?

Source: [Core/Settings/Configuration.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L59)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether delta synchronization is enabled. When `false`, a full synchronization is performed. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Core/Settings/Configuration.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L41)

<a id="keyra"></a>

### Keyra

Gets or sets the Keyra vault key location used to disclose protected values in this configuration. Required only when a configuration actually carries a protected value.

```csharp
public KeyraSettings? Keyra { get; set; }
```

**Type:** [KeyraSettings](KeyraSettings.md "PenguinConverters.Syntra.Core.Settings.KeyraSettings")?

**Example**

{ KeyFile: /etc/syntra/syntra.keyra }

Source: [Core/Settings/Configuration.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L66)

<a id="maxdegreeofparallelism"></a>

### MaxDegreeOfParallelism

Gets or sets the maximum degree of parallelism for entity processing. Defaults to `1`.

```csharp
public int MaxDegreeOfParallelism { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

4

Source: [Core/Settings/Configuration.cs line 54](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L54)

<a id="objectnamespace"></a>

### ObjectNamespace

Gets or sets the name identifying this synchronization job to the host.

```csharp
public string? ObjectNamespace { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Remarks**

The host uses it to name the run so that two of the same job cannot overlap: it is the identity behind the lease the host takes for the duration of a run - a locked file on Windows and Linux, a leased blob in Azure. A host that loads its configuration from a file can fall back to the file name, but one handed the configuration as bytes has no such name and needs this value.

**Example**

ActiveDirectory.ADUser

Source: [Core/Settings/Configuration.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L22)

<a id="schedule"></a>

### Schedule

Gets or sets the CRON schedule expression for recurring synchronization.

```csharp
public string? Schedule { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"0 2 \* \* \*"

Source: [Core/Settings/Configuration.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L47)

<a id="source"></a>

### Source

Gets or sets the source connector configuration.

```csharp
public SourceConfiguration Source { get; set; }
```

**Type:** [SourceConfiguration](SourceConfiguration.md "PenguinConverters.Syntra.Core.Settings.SourceConfiguration")

**Example**

{ Type: PenguinConverters.Syntra.Provider.ActiveDirectory, ServerName: contoso.com }

Source: [Core/Settings/Configuration.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L28)

<a id="target"></a>

### Target

Gets or sets the target connector configuration.

```csharp
public TargetConfiguration Target { get; set; }
```

**Type:** [TargetConfiguration](TargetConfiguration.md "PenguinConverters.Syntra.Core.Settings.TargetConfiguration")

**Example**

{ Type: PenguinConverters.Syntra.Consumer.AzureSQL, TableName: ADUser }

Source: [Core/Settings/Configuration.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Settings/Configuration.cs#L34)
