# PenguinConverters.Syntra.ActiveDirectory.Ldap.IDomainNameResolver interface

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/IDomainNameResolver.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/IDomainNameResolver.cs#L7)

Answers what the domain name system knows about a configured directory server name: the domain controllers a domain registers, and the hosts behind a host name or alias.

```csharp
public interface IDomainNameResolver
```

Implemented by: [PenguinConverters.Syntra.ActiveDirectory.Ldap.DomainNameResolver](DomainNameResolver.md)  

## Methods

| Name | Description |
|---|---|
| [GetDomainControllersAsync(string, string, CancellationToken)](#getdomaincontrollersasync-system-string-system-string-system-threading-cancellationtoken) | Returns the domain controllers a domain registers through service records, in the order their priority and weight ask for. |
| [GetHostNamesAsync(string, CancellationToken)](#gethostnamesasync-system-string-system-threading-cancellationtoken) | Returns the host names behind a name: one per address the name resolves to. |

<a id="getdomaincontrollersasync-system-string-system-string-system-threading-cancellationtoken"></a>

### GetDomainControllersAsync(string, string, CancellationToken)

Returns the domain controllers a domain registers through service records, in the order their priority and weight ask for.

```csharp
Task<IReadOnlyList<string>> GetDomainControllersAsync(string domainName, string? siteName, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `domainName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DNS name of the domain. |
| `siteName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The site to restrict the answer to, or `null` for the whole domain. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt; - The host names of the domain controllers; empty when the name registers none, which is the case for a name that is not a domain.

Source: [ActiveDirectory/Ldap/IDomainNameResolver.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/IDomainNameResolver.cs#L22)

<a id="gethostnamesasync-system-string-system-threading-cancellationtoken"></a>

### GetHostNamesAsync(string, CancellationToken)

Returns the host names behind a name: one per address the name resolves to.

```csharp
Task<IReadOnlyList<string>> GetHostNamesAsync(string name, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | A host name, or an alias of several hosts. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;&gt; - The host names in the order the addresses were returned; the name itself when it cannot be expanded.

Source: [ActiveDirectory/Ldap/IDomainNameResolver.cs line 34](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/IDomainNameResolver.cs#L34)
