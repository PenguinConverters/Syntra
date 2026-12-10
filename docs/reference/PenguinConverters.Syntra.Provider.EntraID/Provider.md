# PenguinConverters.Syntra.Provider.EntraID.Provider class

Namespace: [PenguinConverters.Syntra.Provider.EntraID](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.EntraID](../assemblies/PenguinConverters.Syntra.Provider.EntraID.md)  
Source: [Provider.EntraID/Provider.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L23)

Entra ID (Azure AD) source provider that retrieves entities via the Microsoft Graph API. Supports full synchronization by fetching all objects from the configured endpoint, and delta synchronization using Graph delta tokens. When a level below the endpoint is configured, the provider streams the objects of that level - group members, application owners - instead of the objects the endpoint returns, each with what the object it hangs off declared.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider")  

## Fields

| Name | Description |
|---|---|
| [DeltaSegment](#deltasegment) | The endpoint segment that turns a Graph query into a delta query. |
| [DeltaTokenParameter](#deltatokenparameter) | The OData query parameter carrying the delta token of the previous run. |
| [PropertyIdentity](#propertyidentity) | The Graph property holding the unique identity of an object. |
| [PropertyRemoved](#propertyremoved) | The OData annotation Graph sets on a delta response entry that has been removed. |
| [SelectParameter](#selectparameter) | The OData query parameter carrying the property projection. |

<a id="deltasegment"></a>

### DeltaSegment

The endpoint segment that turns a Graph query into a delta query.

```csharp
public const string DeltaSegment = "delta"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Provider.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L40)

<a id="deltatokenparameter"></a>

### DeltaTokenParameter

The OData query parameter carrying the delta token of the previous run.

```csharp
public const string DeltaTokenParameter = "$deltatoken"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Provider.cs line 45](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L45)

<a id="propertyidentity"></a>

### PropertyIdentity

The Graph property holding the unique identity of an object.

```csharp
public const string PropertyIdentity = "id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Provider.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L30)

<a id="propertyremoved"></a>

### PropertyRemoved

The OData annotation Graph sets on a delta response entry that has been removed.

```csharp
public const string PropertyRemoved = "@removed"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Provider.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L35)

<a id="selectparameter"></a>

### SelectParameter

The OData query parameter carrying the property projection.

```csharp
public const string SelectParameter = "$select"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.EntraID/Provider.cs line 50](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L50)

## Properties

| Name | Description |
|---|---|
| [SourceSettings](#sourcesettings) | Gets or sets the provider configuration. |

<a id="sourcesettings"></a>

### SourceSettings

Gets or sets the provider configuration.

```csharp
protected override object? SourceSettings { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Overrides: [`Provider.SourceSettings`](../PenguinConverters.Syntra.Core.Source/Provider.md#sourcesettings)

Source: [Provider.EntraID/Provider.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L75)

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

Overrides: [`Provider.RetrieveAsync`](../PenguinConverters.Syntra.Core.Source/Provider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Provider.EntraID/Provider.cs line 107](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.EntraID/Provider.cs#L107)
