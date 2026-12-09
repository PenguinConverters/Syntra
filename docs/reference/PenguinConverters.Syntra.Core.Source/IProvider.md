# PenguinConverters.Syntra.Core.Source.IProvider interface

Namespace: [PenguinConverters.Syntra.Core.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md)  
Source: [Core/Source/IProvider.cs line 8](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProvider.cs#L8)

Defines a source data provider that retrieves entities from an external system.

```csharp
public interface IProvider
```

Implemented by: [PenguinConverters.Syntra.Core.Source.Provider](Provider.md)  

## Properties

| Name | Description |
|---|---|
| [HadErrors](#haderrors) | Gets a value indicating whether the retrieval left out anything it should have returned. A provider may complete its stream after a failure; a consumer reads this before it takes what the stream did not carry for deleted. |
| [Metadata](#metadata) | Gets the serialized metadata used for delta synchronization (e.g., USN, delta token, timestamp). Returns `null` when no metadata is available (full sync). |

<a id="haderrors"></a>

### HadErrors

Gets a value indicating whether the retrieval left out anything it should have returned. A provider may complete its stream after a failure; a consumer reads this before it takes what the stream did not carry for deleted.

```csharp
bool HadErrors { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [Core/Source/IProvider.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProvider.cs#L23)

<a id="metadata"></a>

### Metadata

Gets the serialized metadata used for delta synchronization (e.g., USN, delta token, timestamp). Returns `null` when no metadata is available (full sync).

```csharp
byte[]? Metadata { get; }
```

**Type:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]?

Source: [Core/Source/IProvider.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProvider.cs#L16)

## Methods

| Name | Description |
|---|---|
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |

<a id="retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken"></a>

### RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)

Asynchronously streams entities from the source system, projecting only the specified properties.

```csharp
IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `properties` | [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1 "System.Collections.Generic.IEnumerable<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; | The property names to retrieve for each entity. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity")&gt; - An asynchronous stream of entities from the source.

Source: [Core/Source/IProvider.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Core/Source/IProvider.cs#L35)
