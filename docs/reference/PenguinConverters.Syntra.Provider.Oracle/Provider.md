# PenguinConverters.Syntra.Provider.Oracle.Provider class

Namespace: [PenguinConverters.Syntra.Provider.Oracle](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md)  
Source: [Provider.Oracle/Provider.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/Provider.cs#L21)

Oracle source provider that reads the rows of a table or view, one entity per row. A full run reads every row the clause admits. A delta run reads the rows whose offset column lies above the highest value the previous run read. Every run stores the highest value it read, and a configured deleted column delivers the rows it marks as deleted.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider")  

## Properties

| Name | Description |
|---|---|
| [SourceSettings](#sourcesettings) | Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way. |

<a id="sourcesettings"></a>

### SourceSettings

Gets the configuration of this connector, whose settings a configuration may refer to as `<%Source:Name%>`. A setting holding a secret is never available that way.

```csharp
protected override object? SourceSettings { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Overrides: [`Provider.SourceSettings`](../PenguinConverters.Syntra.Core.Source/Provider.md#sourcesettings)

Source: [Provider.Oracle/Provider.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/Provider.cs#L53)

## Methods

| Name | Description |
|---|---|
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |

<a id="retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken"></a>

### RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)

Asynchronously streams entities from the source system, projecting only the specified properties.

```csharp
public override IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The property names to retrieve for each entity. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")&gt; - An asynchronous stream of entities from the source.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the configuration has no table or connection string, when a secret cannot be disclosed, or when the clause carries an unknown placeholder. |
| OracleException | Thrown when Oracle fails the connection or the query. |

Overrides: [`Provider.RetrieveAsync`](../PenguinConverters.Syntra.Core.Source/Provider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Provider.Oracle/Provider.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Oracle/Provider.cs#L69)
