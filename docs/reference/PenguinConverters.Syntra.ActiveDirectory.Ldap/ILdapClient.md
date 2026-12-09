# PenguinConverters.Syntra.ActiveDirectory.Ldap.ILdapClient interface

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/ILdapClient.cs line 10](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L10)

One authenticated session with a directory server, independent of the LDAP client library that carries it. Every failure of a directory operation surfaces as a [`DirectoryRequestException`](DirectoryRequestException.md).

```csharp
public interface ILdapClient : IAsyncDisposable
```

Implements: [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  
Implemented by: [PenguinConverters.Syntra.ActiveDirectory.Ldap.MicrosoftLdapClient](MicrosoftLdapClient.md), [PenguinConverters.Syntra.ActiveDirectory.Ldap.NovellLdapClient](NovellLdapClient.md)  

## Methods

| Name | Description |
|---|---|
| [AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Creates an entry. |
| [ConnectAsync(LdapClientSettings, NetworkCredential, CancellationToken)](#connectasync-penguinconverters-syntra-activedirectory-ldap-ldapclientsettings-system-net-networkcredential-system-threading-cancellationtoken) | Connects to the directory server and binds. |
| [DeleteAsync(string, CancellationToken)](#deleteasync-system-string-system-threading-cancellationtoken) | Deletes an entry. |
| [ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Applies changes to the attributes of one entry as a single operation. |
| [SearchAsync(SearchQuery, byte\[\], CancellationToken)](#searchasync-penguinconverters-syntra-activedirectory-ldap-searchquery-system-byte-system-threading-cancellationtoken) | Returns one page of a search. |

<a id="addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Creates an entry.

```csharp
Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the new entry. |
| `attributes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The attributes of the new entry. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the entry exists.

Source: [ActiveDirectory/Ldap/ILdapClient.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L42)

<a id="connectasync-penguinconverters-syntra-activedirectory-ldap-ldapclientsettings-system-net-networkcredential-system-threading-cancellationtoken"></a>

### ConnectAsync(LdapClientSettings, NetworkCredential, CancellationToken)

Connects to the directory server and binds.

```csharp
Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `settings` | [LdapClientSettings](LdapClientSettings.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientSettings") | Where and how to connect. |
| `credential` | [NetworkCredential](https://learn.microsoft.com/dotnet/api/system.net.networkcredential "System.Net.NetworkCredential")? | The account to bind as, or `null` to bind as the account the process runs under where the client supports that. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the session is bound.

Source: [ActiveDirectory/Ldap/ILdapClient.cs line 24](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L24)

<a id="deleteasync-system-string-system-threading-cancellationtoken"></a>

### DeleteAsync(string, CancellationToken)

Deletes an entry.

```csharp
Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the entry. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the entry is deleted.

Source: [ActiveDirectory/Ldap/ILdapClient.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L59)

<a id="modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Applies changes to the attributes of one entry as a single operation.

```csharp
Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the entry. |
| `changes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The changes to apply. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the changes are applied.

Source: [ActiveDirectory/Ldap/ILdapClient.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L51)

<a id="searchasync-penguinconverters-syntra-activedirectory-ldap-searchquery-system-byte-system-threading-cancellationtoken"></a>

### SearchAsync(SearchQuery, byte\[\], CancellationToken)

Returns one page of a search.

```csharp
Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `query` | [SearchQuery](SearchQuery.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchQuery") | The search to run. |
| `cookie` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The cookie of the previous page, or `null` for the first page. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[SearchPage](SearchPage.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchPage")&gt; - The entries of the page and the cookie that continues the search.

Source: [ActiveDirectory/Ldap/ILdapClient.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/ILdapClient.cs#L33)
