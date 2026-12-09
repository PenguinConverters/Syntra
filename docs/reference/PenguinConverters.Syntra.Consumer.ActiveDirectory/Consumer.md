# PenguinConverters.Syntra.Consumer.ActiveDirectory.Consumer class

Namespace: [PenguinConverters.Syntra.Consumer.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Consumer.ActiveDirectory.md)  
Source: [Consumer.ActiveDirectory/Consumer.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L32)

Active Directory consumer that writes source entities to the directory via LDAP.

```csharp
public class Consumer : Consumer, ISynchronizable, IAsyncDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Consumer](../PenguinConverters.Syntra.Core.Target/Consumer.md "PenguinConverters.Syntra.Core.Target.Consumer") → Consumer  
Implements: [IConsumer](../PenguinConverters.Syntra.Core.Target/IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer"), [ISynchronizable](../PenguinConverters.Syntra.Core.Target/ISynchronizable.md "PenguinConverters.Syntra.Core.Target.ISynchronizable"), [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  

## Remarks

Each entity is matched to one directory object through the single-valued primary key attributes, combined with the configured filter below the configured base DN. A missing object is created, an existing one has its attributes brought in line, and an object the source reports as deleted is removed when object deletion is enabled. When a multi-valued attribute is a primary key, each entity is one value of that attribute on the matched object - one member of a group. A delta run adds or removes that value as the entity arrives. A full run collects the values the source delivers and reconciles them when the stream has ended: missing values are added, surplus values are removed, and the removal is refused as a whole when it exceeds the thresholds. Nothing is reconciled unless the source stream ended without an error, because an incomplete stream makes everything it did not deliver look surplus.

## Fields

| Name | Description |
|---|---|
| [DistinguishedNameAttribute](#distinguishednameattribute) | The distinguishedName attribute constant. |

<a id="distinguishednameattribute"></a>

### DistinguishedNameAttribute

The distinguishedName attribute constant.

```csharp
public const string DistinguishedNameAttribute = "distinguishedName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.ActiveDirectory/Consumer.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L39)

## Methods

| Name | Description |
|---|---|
| [DisposeAsync()](#disposeasync) | Asynchronously closes the LDAP connection. |
| [FinalizeAsync(IProvider, CancellationToken)](#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously finalizes the synchronization, performing any cleanup or post-processing. |
| [SynchronizeAsync(IProvider, CancellationToken)](#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken) | Asynchronously synchronizes entities from the given provider to the target system. |
| [UpdateEntityAsync(IEntity, CancellationToken)](#updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken) | Asynchronously writes a single entity to Active Directory: finds the object the entity identifies, creates it when it is missing, brings its attributes in line when it exists, and applies or records the value of a multi-valued primary key. |

<a id="disposeasync"></a>

### DisposeAsync()

Asynchronously closes the LDAP connection.

```csharp
public ValueTask DisposeAsync()
```

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the connection is closed.

Implements: [`IAsyncDisposable.DisposeAsync`](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable.disposeasync)

Source: [Consumer.ActiveDirectory/Consumer.cs line 233](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L233)

<a id="finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### FinalizeAsync(IProvider, CancellationToken)

Asynchronously finalizes the synchronization, performing any cleanup or post-processing.

```csharp
public override Task FinalizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider used during synchronization. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the finalization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when finalization has finished.

Overrides: [`Consumer.FinalizeAsync`](../PenguinConverters.Syntra.Core.Target/Consumer.md#finalizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Consumer.ActiveDirectory/Consumer.cs line 182](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L182)

<a id="synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken"></a>

### SynchronizeAsync(IProvider, CancellationToken)

Asynchronously synchronizes entities from the given provider to the target system.

```csharp
public override Task SynchronizeAsync(IProvider provider, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | The source provider to read entities from. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the synchronization. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when synchronization has finished.

Overrides: [`Consumer.SynchronizeAsync`](../PenguinConverters.Syntra.Core.Target/Consumer.md#synchronizeasync-penguinconverters-syntra-core-source-iprovider-system-threading-cancellationtoken)

Source: [Consumer.ActiveDirectory/Consumer.cs line 106](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L106)

<a id="updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken"></a>

### UpdateEntityAsync(IEntity, CancellationToken)

Asynchronously writes a single entity to Active Directory: finds the object the entity identifies, creates it when it is missing, brings its attributes in line when it exists, and applies or records the value of a multi-valued primary key.

```csharp
public ValueTask UpdateEntityAsync(IEntity entity, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `entity` | [IEntity](../PenguinConverters.Syntra.Core.Entities/IEntity.md "PenguinConverters.Syntra.Core.Entities.IEntity") | The entity to synchronize to Active Directory. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the update. |

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the entity has been written to the directory.

Implements: [`ISynchronizable.UpdateEntityAsync`](../PenguinConverters.Syntra.Core.Target/ISynchronizable.md#updateentityasync-penguinconverters-syntra-core-entities-ientity-system-threading-cancellationtoken)

**Remarks**

A failure of the directory to accept the write is logged and recorded on [`Consumer.HadErrors`](../PenguinConverters.Syntra.Core.Target/Consumer.md#haderrors); the remaining entities are still processed.

Source: [Consumer.ActiveDirectory/Consumer.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Consumer.ActiveDirectory/Consumer.cs#L161)
