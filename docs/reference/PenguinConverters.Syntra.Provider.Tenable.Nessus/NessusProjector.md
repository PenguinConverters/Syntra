# PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusProjector class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Nessus](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Nessus/NessusProjector.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusProjector.cs#L19)

Projects a parsed record onto the property bag a consumer stores, and fingerprints it.

```csharp
public static class NessusProjector
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NessusProjector  

## Remarks

The record types are plain property carriers whose shape is the column set, so reading them by reflection keeps the projection in step with the type instead of requiring a second list of names to be maintained beside it. The property list per type is resolved once and cached.

## Fields

| Name | Description |
|---|---|
| [FingerprintProperty](#fingerprintproperty) | Property the record fingerprint is written to. |

<a id="fingerprintproperty"></a>

### FingerprintProperty

Property the record fingerprint is written to.

```csharp
public const string FingerprintProperty = "MD5HashCode"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Nessus/NessusProjector.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusProjector.cs#L26)

## Methods

| Name | Description |
|---|---|
| [Fingerprint(QuickDictionary)](#fingerprint-penguinconverters-syntra-core-types-quickdictionary) | Returns the fingerprint of a property bag. |
| [Project(NessusRecord)](#project-penguinconverters-syntra-provider-tenable-nessus-nessusrecord) | Projects a record onto a property bag and stamps it with its fingerprint. |

<a id="fingerprint-penguinconverters-syntra-core-types-quickdictionary"></a>

### Fingerprint(QuickDictionary)

Returns the fingerprint of a property bag.

```csharp
public static string Fingerprint(QuickDictionary properties)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") | The property bag. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The fingerprint, base-64 encoded.

**Remarks**

This identifies a record by its content, so that the same observation read from two exports resolves to one row. It is not a security control: it distinguishes records, it does not authenticate them. The name is kept as the legacy connector wrote it so that a consumer keying on the column keeps working.

Source: [Provider.Tenable/Nessus/NessusProjector.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusProjector.cs#L80)

<a id="project-penguinconverters-syntra-provider-tenable-nessus-nessusrecord"></a>

### Project(NessusRecord)

Projects a record onto a property bag and stamps it with its fingerprint.

```csharp
public static QuickDictionary Project(NessusRecord record)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `record` | [NessusRecord](NessusRecord.md "PenguinConverters.Syntra.Provider.Tenable.Nessus.NessusRecord") | The record. |

**Returns:** [QuickDictionary](../PenguinConverters.Syntra.Core.Types/QuickDictionary.md "PenguinConverters.Syntra.Core.Types.QuickDictionary") - The property bag.

Source: [Provider.Tenable/Nessus/NessusProjector.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Nessus/NessusProjector.cs#L53)
