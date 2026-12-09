# PenguinConverters.Syntra.Api.Execution.RowShape class

Namespace: [PenguinConverters.Syntra.Api.Execution](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Execution/RowShape.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/RowShape.cs#L12)

The shape rows of one result are written in. A column name that holds the nesting separator is a path: `Buttons=>Approve=>.Method` is written as the member `.Method` of the object `Approve` inside the object `Buttons`. The names are parsed once per result, and every row is then written from that plan.

```csharp
public sealed class RowShape
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → RowShape  

## Constructors

| Name | Description |
|---|---|
| [RowShape(IReadOnlyList&lt;string&gt;)](#ctor-system-collections-generic-ireadonlylist-system-string) | Initializes a new instance of the [`RowShape`](RowShape.md) class. |

<a id="ctor-system-collections-generic-ireadonlylist-system-string"></a>

### RowShape(IReadOnlyList&lt;string&gt;)

Initializes a new instance of the [`RowShape`](RowShape.md) class.

```csharp
public RowShape(IReadOnlyList<string?> names)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `names` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt; | Name of each column of the result, by ordinal; a `null` leaves the column out. |

Source: [Api/Execution/RowShape.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/RowShape.cs#L40)

## Fields

| Name | Description |
|---|---|
| [ValueMember](#valuemember) | Name a value is written under when its column is also the parent of nested columns. |

<a id="valuemember"></a>

### ValueMember

Name a value is written under when its column is also the parent of nested columns.

```csharp
public const string ValueMember = ".Value"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/Execution/RowShape.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/RowShape.cs#L19)

## Methods

| Name | Description |
|---|---|
| [Write(Utf8JsonWriter, object\[\])](#write-system-text-json-utf8jsonwriter-system-object) | Writes one row as an object. |
| [WriteMembers(Utf8JsonWriter, object\[\])](#writemembers-system-text-json-utf8jsonwriter-system-object) | Writes the members of one row into an object that is already open. |

<a id="write-system-text-json-utf8jsonwriter-system-object"></a>

### Write(Utf8JsonWriter, object\[\])

Writes one row as an object.

```csharp
public void Write(Utf8JsonWriter writer, object?[] values)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `writer` | [Utf8JsonWriter](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonwriter "System.Text.Json.Utf8JsonWriter") | The writer of the response. |
| `values` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?[] | The values of the row, by ordinal. |

Source: [Api/Execution/RowShape.cs line 85](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/RowShape.cs#L85)

<a id="writemembers-system-text-json-utf8jsonwriter-system-object"></a>

### WriteMembers(Utf8JsonWriter, object\[\])

Writes the members of one row into an object that is already open.

```csharp
public void WriteMembers(Utf8JsonWriter writer, object?[] values)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `writer` | [Utf8JsonWriter](https://learn.microsoft.com/dotnet/api/system.text.json.utf8jsonwriter "System.Text.Json.Utf8JsonWriter") | The writer of the response. |
| `values` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?[] | The values of the row, by ordinal. |

Source: [Api/Execution/RowShape.cs line 97](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Execution/RowShape.cs#L97)
