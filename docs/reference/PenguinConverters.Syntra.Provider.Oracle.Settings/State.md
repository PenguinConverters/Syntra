# PenguinConverters.Syntra.Provider.Oracle.Settings.State class

Namespace: [PenguinConverters.Syntra.Provider.Oracle.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md)  
Source: [Provider.Oracle/Settings/State.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Settings/State.cs#L7)

The synchronization state the Oracle provider stores after a run: the highest value of the offset column it read, and what it needs to bind that value with the type of the column.

```csharp
public class State
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → State  

## Properties

| Name | Description |
|---|---|
| [Offset](#offset) | Gets or sets the highest value read, in invariant culture; a date and time in round-trip format. |
| [OffsetColumn](#offsetcolumn) | Gets or sets the offset column the value was read from. A state for another column is not used. |
| [OffsetType](#offsettype) | Gets or sets the .NET type the value was read as, such as `System.Decimal` or `System.DateTime`. |
| [OracleType](#oracletype) | Gets or sets the Oracle type of the offset column, such as `Date`, `TimeStamp` or `Decimal`, so the value is bound with the type of the column it is compared with. |

<a id="offset"></a>

### Offset

Gets or sets the highest value read, in invariant culture; a date and time in round-trip format.

```csharp
public string? Offset { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Oracle/Settings/State.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Settings/State.cs#L21)

<a id="offsetcolumn"></a>

### OffsetColumn

Gets or sets the offset column the value was read from. A state for another column is not used.

```csharp
public string? OffsetColumn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Oracle/Settings/State.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Settings/State.cs#L15)

<a id="offsettype"></a>

### OffsetType

Gets or sets the .NET type the value was read as, such as `System.Decimal` or `System.DateTime`.

```csharp
public string? OffsetType { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Oracle/Settings/State.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Settings/State.cs#L27)

<a id="oracletype"></a>

### OracleType

Gets or sets the Oracle type of the offset column, such as `Date`, `TimeStamp` or `Decimal`, so the value is bound with the type of the column it is compared with.

```csharp
public string? OracleType { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Provider.Oracle/Settings/State.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Oracle/Settings/State.cs#L33)
