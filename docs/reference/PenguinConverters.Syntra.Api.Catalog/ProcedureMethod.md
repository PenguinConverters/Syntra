# PenguinConverters.Syntra.Api.Catalog.ProcedureMethod class

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/ProcedureMethod.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/ProcedureMethod.cs#L6)

Decides which HTTP method a stored procedure answers to.

```csharp
public static class ProcedureMethod
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProcedureMethod  

## Methods

| Name | Description |
|---|---|
| [Resolve(string, string)](#resolve-system-string-system-string) | Resolves the method of a stored procedure. |

<a id="resolve-system-string-system-string"></a>

### Resolve(string, string)

Resolves the method of a stored procedure.

```csharp
public static string Resolve(string procedureName, string? declaredMethod)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `procedureName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name of the procedure. |
| `declaredMethod` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | Value of the [`ExtendedProperty.Method`](ExtendedProperty.md#method) property of the procedure, or `null` when it has none. |

**Returns:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") - The declared method when it is one a procedure may answer to. Otherwise the method the suffix of the name stands for: `_CREATE` is `POST`, `_UPDATE` is `PATCH`, `_MERGE` is `PUT` and `_DELETE` is `DELETE`. Any other name is `POST`.

Source: [Api/Catalog/ProcedureMethod.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Catalog/ProcedureMethod.cs#L34)
