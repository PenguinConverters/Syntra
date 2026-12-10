# PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapConnectionExtensions class

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapConnectionExtensions.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapConnectionExtensions.cs#L11)

Provides Task-based (TAP) wrappers over the APM methods exposed by [`LdapConnection`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.ldapconnection). `System.DirectoryServices.Protocols` ships only the `BeginSendRequest` / `EndSendRequest` pair, so these adapters bridge it to `await` and map [`CancellationToken`](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken) onto [`LdapConnection.Abort`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.ldapconnection.abort).

```csharp
public static class LdapConnectionExtensions
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → LdapConnectionExtensions  

## Methods

| Name | Description |
|---|---|
| [SendRequestAsync(LdapConnection, DirectoryRequest, CancellationToken)](#sendrequestasync-system-directoryservices-protocols-ldapconnection-system-directoryservices-protocols-directoryrequest-system-threading-cancellationtoken) | Sends an LDAP request asynchronously and returns the directory response. |
| [SendRequestAsync&lt;TResponse&gt;(LdapConnection, DirectoryRequest, CancellationToken)](#sendrequestasync-1-system-directoryservices-protocols-ldapconnection-system-directoryservices-protocols-directoryrequest-system-threading-cancellationtoken) | Sends an LDAP request asynchronously and returns the response cast to `TResponse`. |

<a id="sendrequestasync-system-directoryservices-protocols-ldapconnection-system-directoryservices-protocols-directoryrequest-system-threading-cancellationtoken"></a>

### SendRequestAsync(LdapConnection, DirectoryRequest, CancellationToken)

Sends an LDAP request asynchronously and returns the directory response.

```csharp
public static Task<DirectoryResponse> SendRequestAsync(this LdapConnection connection, DirectoryRequest request, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [LdapConnection](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.ldapconnection "System.DirectoryServices.Protocols.LdapConnection") | The LDAP connection to send the request on. |
| `request` | [DirectoryRequest](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.directoryrequest "System.DirectoryServices.Protocols.DirectoryRequest") | The directory request to send. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. When signalled, the in-flight request is aborted via [`LdapConnection.Abort`](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.ldapconnection.abort) and the returned task transitions to canceled. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[DirectoryResponse](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.directoryresponse "System.DirectoryServices.Protocols.DirectoryResponse")&gt; - The directory response returned by the server.

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentNullException](https://learn.microsoft.com/dotnet/api/system.argumentnullexception "System.ArgumentNullException") | Thrown when `connection` or `request` is `null`. |

Source: [ActiveDirectory/Ldap/LdapConnectionExtensions.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapConnectionExtensions.cs#L28)

<a id="sendrequestasync-1-system-directoryservices-protocols-ldapconnection-system-directoryservices-protocols-directoryrequest-system-threading-cancellationtoken"></a>

### SendRequestAsync&lt;TResponse&gt;(LdapConnection, DirectoryRequest, CancellationToken)

Sends an LDAP request asynchronously and returns the response cast to `TResponse`.

```csharp
public static Task<TResponse> SendRequestAsync<TResponse>(this LdapConnection connection, DirectoryRequest request, CancellationToken cancellationToken = default(CancellationToken)) where TResponse : DirectoryResponse
```

**Type parameters**

| Name | Description |
|---|---|
| `TResponse` | The expected response type. |

**Parameters**

| Name | Type | Description |
|---|---|---|
| `connection` | [LdapConnection](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.ldapconnection "System.DirectoryServices.Protocols.LdapConnection") | The LDAP connection to send the request on. |
| `request` | [DirectoryRequest](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.directoryrequest "System.DirectoryServices.Protocols.DirectoryRequest") | The directory request to send. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;TResponse&gt; - The directory response, cast to `TResponse`.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the server returns a response that is not a `TResponse`. |

Source: [ActiveDirectory/Ldap/LdapConnectionExtensions.cs line 92](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapConnectionExtensions.cs#L92)
