# PenguinConverters.Syntra.ActiveDirectory.Ldap.DomainNameResolver class

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L11)

Resolves directory server names through the name servers of the operating system.

```csharp
public sealed class DomainNameResolver : IDomainNameResolver
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → DomainNameResolver  
Implements: [IDomainNameResolver](IDomainNameResolver.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.IDomainNameResolver")  

## Fields

| Name | Description |
|---|---|
| [DomainServicePattern](#domainservicepattern) | The service record naming the domain controllers of a domain; the placeholder takes the DNS name of the domain. |
| [SiteServicePattern](#siteservicepattern) | The service record naming the domain controllers serving a site; the placeholders take the site and the DNS name of the domain. |

<a id="domainservicepattern"></a>

### DomainServicePattern

The service record naming the domain controllers of a domain; the placeholder takes the DNS name of the domain.

```csharp
public const string DomainServicePattern = "_ldap._tcp.dc._msdcs.{0}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L19)

<a id="siteservicepattern"></a>

### SiteServicePattern

The service record naming the domain controllers serving a site; the placeholders take the site and the DNS name of the domain.

```csharp
public const string SiteServicePattern = "_ldap._tcp.{0}._sites.dc._msdcs.{1}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L25)

## Methods

| Name | Description |
|---|---|
| [GetDomainControllersAsync(string, string, CancellationToken)](#getdomaincontrollersasync-system-string-system-string-system-threading-cancellationtoken) | Returns the domain controllers a domain registers through service records, in the order their priority and weight ask for. |
| [GetHostNamesAsync(string, CancellationToken)](#gethostnamesasync-system-string-system-threading-cancellationtoken) | Returns the host names behind a name: one per address the name resolves to. |
| [Order(IReadOnlyList&lt;(string Host, int Priority, int Weight)&gt;)](#order-system-collections-generic-ireadonlylist-system-valuetuple-system-string-system-int32-system-int32) | Orders service records the way their priority and weight ask for: lower priority first, and within one priority a random order in which a record is drawn in proportion to its weight. |

<a id="getdomaincontrollersasync-system-string-system-string-system-threading-cancellationtoken"></a>

### GetDomainControllersAsync(string, string, CancellationToken)

Returns the domain controllers a domain registers through service records, in the order their priority and weight ask for.

```csharp
public Task<IReadOnlyList<string>> GetDomainControllersAsync(string domainName, string? siteName, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `domainName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DNS name of the domain. |
| `siteName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The site to restrict the answer to, or `null` for the whole domain. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt; - The host names of the domain controllers; empty when the name registers none, which is the case for a name that is not a domain.

Implements: [`IDomainNameResolver.GetDomainControllersAsync`](IDomainNameResolver.md#getdomaincontrollersasync-system-string-system-string-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L32)

<a id="gethostnamesasync-system-string-system-threading-cancellationtoken"></a>

### GetHostNamesAsync(string, CancellationToken)

Returns the host names behind a name: one per address the name resolves to.

```csharp
public Task<IReadOnlyList<string>> GetHostNamesAsync(string name, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | A host name, or an alias of several hosts. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt; - The host names in the order the addresses were returned; the name itself when it cannot be expanded.

Implements: [`IDomainNameResolver.GetHostNamesAsync`](IDomainNameResolver.md#gethostnamesasync-system-string-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L70)

<a id="order-system-collections-generic-ireadonlylist-system-valuetuple-system-string-system-int32-system-int32"></a>

### Order(IReadOnlyList&lt;(string Host, int Priority, int Weight)&gt;)

Orders service records the way their priority and weight ask for: lower priority first, and within one priority a random order in which a record is drawn in proportion to its weight.

```csharp
public static IReadOnlyList<string> Order(IReadOnlyList<(string Host, int Priority, int Weight)> records)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `records` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;([string](https://learn.microsoft.com/dotnet/api/system.string "System.String") Host, [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") Priority, [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") Weight)&gt; | The records. |

**Returns:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt; - The host names in the order to try them.

Source: [ActiveDirectory/Ldap/DomainNameResolver.cs line 120](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/DomainNameResolver.cs#L120)
