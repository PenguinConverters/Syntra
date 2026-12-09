# PenguinConverters.Syntra.ActiveDirectory.Ldap.NovellLdapClient class

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 17](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L17)

An [`ILdapClient`](ILdapClient.md) carried by the managed `Novell.Directory.Ldap` library.

```csharp
public sealed class NovellLdapClient : ILdapClient
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → NovellLdapClient  
Implements: [ILdapClient](ILdapClient.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.ILdapClient"), [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  

## Remarks

The library needs no native LDAP client and speaks LDAPS through the runtime's own TLS stack, validating the server certificate against the trust store of the operating system. It binds with a user name and password; it cannot bind as the account the process runs under.

## Methods

| Name | Description |
|---|---|
| [AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Creates an entry. |
| [ConnectAsync(LdapClientSettings, NetworkCredential, CancellationToken)](#connectasync-penguinconverters-syntra-activedirectory-ldap-ldapclientsettings-system-net-networkcredential-system-threading-cancellationtoken) | Connects to the directory server and binds. |
| [DeleteAsync(string, CancellationToken)](#deleteasync-system-string-system-threading-cancellationtoken) | Deletes an entry. |
| [DisposeAsync()](#disposeasync) | Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources asynchronously. |
| [EncodeSecurityDescriptorFlags(SecurityMasks)](#encodesecuritydescriptorflags-system-directoryservices-protocols-securitymasks) | Encodes the value of the security descriptor flags control: a BER sequence holding the flags as one integer. |
| [ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Applies changes to the attributes of one entry as a single operation. |
| [SearchAsync(SearchQuery, byte\[\], CancellationToken)](#searchasync-penguinconverters-syntra-activedirectory-ldap-searchquery-system-byte-system-threading-cancellationtoken) | Returns one page of a search. |

<a id="addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Creates an entry.

```csharp
public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the new entry. |
| `attributes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The attributes of the new entry. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the entry exists.

Implements: [`ILdapClient.AddAsync`](ILdapClient.md#addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 204](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L204)

<a id="connectasync-penguinconverters-syntra-activedirectory-ldap-ldapclientsettings-system-net-networkcredential-system-threading-cancellationtoken"></a>

### ConnectAsync(LdapClientSettings, NetworkCredential, CancellationToken)

Connects to the directory server and binds.

```csharp
public Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `settings` | [LdapClientSettings](LdapClientSettings.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientSettings") | Where and how to connect. |
| `credential` | [NetworkCredential](https://learn.microsoft.com/dotnet/api/system.net.networkcredential "System.Net.NetworkCredential")? | The account to bind as, or `null` to bind as the account the process runs under where the client supports that. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the session is bound.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when no credential is supplied. |

Implements: [`ILdapClient.ConnectAsync`](ILdapClient.md#connectasync-penguinconverters-syntra-activedirectory-ldap-ldapclientsettings-system-net-networkcredential-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L59)

<a id="deleteasync-system-string-system-threading-cancellationtoken"></a>

### DeleteAsync(string, CancellationToken)

Deletes an entry.

```csharp
public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the entry. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the entry is deleted.

Implements: [`ILdapClient.DeleteAsync`](ILdapClient.md#deleteasync-system-string-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 259](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L259)

<a id="disposeasync"></a>

### DisposeAsync()

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources asynchronously.

```csharp
public ValueTask DisposeAsync()
```

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that represents the asynchronous dispose operation.

Implements: [`IAsyncDisposable.DisposeAsync`](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable.disposeasync)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 274](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L274)

<a id="encodesecuritydescriptorflags-system-directoryservices-protocols-securitymasks"></a>

### EncodeSecurityDescriptorFlags(SecurityMasks)

Encodes the value of the security descriptor flags control: a BER sequence holding the flags as one integer.

```csharp
public static byte[] EncodeSecurityDescriptorFlags(SecurityMasks flags)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `flags` | [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks") | The parts of the security descriptor to return. |

**Returns:** [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] - The encoded control value.

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 353](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L353)

<a id="modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Applies changes to the attributes of one entry as a single operation.

```csharp
public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the entry. |
| `changes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The changes to apply. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the changes are applied.

Implements: [`ILdapClient.ModifyAsync`](ILdapClient.md#modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 229](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L229)

<a id="searchasync-penguinconverters-syntra-activedirectory-ldap-searchquery-system-byte-system-threading-cancellationtoken"></a>

### SearchAsync(SearchQuery, byte\[\], CancellationToken)

Returns one page of a search.

```csharp
public Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `query` | [SearchQuery](SearchQuery.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchQuery") | The search to run. |
| `cookie` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The cookie of the previous page, or `null` for the first page. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[SearchPage](SearchPage.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchPage")&gt; - The entries of the page and the cookie that continues the search.

Implements: [`ILdapClient.SearchAsync`](ILdapClient.md#searchasync-penguinconverters-syntra-activedirectory-ldap-searchquery-system-byte-system-threading-cancellationtoken)

Source: [ActiveDirectory/Ldap/NovellLdapClient.cs line 110](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/NovellLdapClient.cs#L110)
