# PenguinConverters.Syntra.Provider.Tenable.Source.FunctionPlaceholder class

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Source/FunctionPlaceholder.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/FunctionPlaceholder.cs#L12)

Reads a call written into an endpoint, such as `rest/report/<%ReportId(Weekly Scan)%>/download`.

```csharp
public static class FunctionPlaceholder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → FunctionPlaceholder  

## Remarks

An endpoint that names a report cannot be written down in full, because the identifier changes every time the report runs. Writing the lookup into the endpoint keeps that a configuration concern rather than a code one.

## Fields

| Name | Description |
|---|---|
| [Prefix](#prefix) | Opening delimiter of a call. |
| [Suffix](#suffix) | Closing delimiter of a call. |

<a id="prefix"></a>

### Prefix

Opening delimiter of a call.

```csharp
public const string Prefix = "<%"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/FunctionPlaceholder.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/FunctionPlaceholder.cs#L19)

<a id="suffix"></a>

### Suffix

Closing delimiter of a call.

```csharp
public const string Suffix = "%>"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tenable/Source/FunctionPlaceholder.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/FunctionPlaceholder.cs#L24)

## Methods

| Name | Description |
|---|---|
| [TryParse(string, out string, out string, out string\[\])](#tryparse-system-string-system-string-system-string-system-string) | Reads the first call an endpoint carries. |

<a id="tryparse-system-string-system-string-system-string-system-string"></a>

### TryParse(string, out string, out string, out string\[\])

Reads the first call an endpoint carries.

```csharp
public static bool TryParse(string? endPoint, out string placeholder, out string name, out string[] arguments)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `endPoint` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The endpoint. |
| `placeholder` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | When this method returns `true`, the whole placeholder including its delimiters, so that the caller can substitute the result for it. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | When this method returns `true`, the name of the call. |
| `arguments` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | When this method returns `true`, its arguments. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the endpoint carries a call; otherwise, `false`.

Source: [Provider.Tenable/Source/FunctionPlaceholder.cs line 41](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/FunctionPlaceholder.cs#L41)
