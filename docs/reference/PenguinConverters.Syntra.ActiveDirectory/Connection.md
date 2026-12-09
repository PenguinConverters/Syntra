# PenguinConverters.Syntra.ActiveDirectory.Connection class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Connection.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L25)

Provides LDAP connectivity to Active Directory: paged search, range retrieval of large attributes, object creation, attribute modification, deletion and credential validation.

```csharp
public class Connection : IAsyncDisposable, IDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Connection  
Implements: [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

The session is carried by an [`ILdapClient`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/ILdapClient.md). [`LdapClientVendor.Auto`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#auto) selects the Microsoft client on Windows and the Novell client everywhere else, so a host on Linux or Unix reaches the directory over LDAPS without a native LDAP library. One session is opened on first use and reused for every operation until the connection is disposed.

## Constructors

| Name | Description |
|---|---|
| [Connection()](#ctor) | Initializes a new instance of the [`Connection`](Connection.md) class. |
| [Connection(ILogger)](#ctor-microsoft-extensions-logging-ilogger) | Initializes a new instance of the [`Connection`](Connection.md) class with a logger. |

<a id="ctor"></a>

### Connection()

Initializes a new instance of the [`Connection`](Connection.md) class.

```csharp
public Connection()
```

Source: [ActiveDirectory/Connection.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L60)

<a id="ctor-microsoft-extensions-logging-ilogger"></a>

### Connection(ILogger)

Initializes a new instance of the [`Connection`](Connection.md) class with a logger.

```csharp
public Connection(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger instance. |

Source: [ActiveDirectory/Connection.cs line 69](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L69)

## Fields

| Name | Description |
|---|---|
| [DefaultTimeoutSeconds](#defaulttimeoutseconds) | The default longest duration of a single request, in seconds. |

<a id="defaulttimeoutseconds"></a>

### DefaultTimeoutSeconds

The default longest duration of a single request, in seconds.

```csharp
public const int DefaultTimeoutSeconds = 600
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Connection.cs line 32](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L32)

## Properties

| Name | Description |
|---|---|
| [AuthenticationType](#authenticationtype) | Gets or sets the authentication type for the LDAP connection. The Novell client binds with a user name and password whatever this is set to. |
| [BaseSearchDn](#basesearchdn) | Gets or sets the base distinguished name for LDAP searches. |
| [ClientFactory](#clientfactory) | Gets or sets the function that creates the LDAP client for a vendor. `null` creates the built-in client of the vendor. |
| [DecodersByName](#decodersbyname) | Gets the decoders keyed by attribute name. A decoder receives every value of the attribute as the bytes the server sent and returns what is surfaced for it. |
| [Decryptor](#decryptor) | Gets or sets the Keyra decryptor used to disclose protected credentials. Owned by the synchronization pipeline; never disposed here. |
| [DefaultDecoder](#defaultdecoder) | Gets or sets the decoder applied to an attribute that has none registered by name. |
| [DomainControllers](#domaincontrollers) | Gets or sets the list of domain controllers. The session is opened against the first. |
| [FullyQualifiedDnsHostName](#fullyqualifieddnshostname) | Gets or sets a value indicating whether the first domain controller names one host. `false` lets the Microsoft client on Windows treat the name as a domain and locate one of its domain controllers; the Novell client always connects to the name as given. |
| [PageSize](#pagesize) | Gets or sets the page size for paged LDAP search results; `0` disables paging. |
| [Password](#password) | Gets or sets the password credential as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md). |
| [Port](#port) | Gets or sets the LDAP port number. Defaults to 636 (LDAPS). |
| [ReferralChasingOptions](#referralchasingoptions) | Gets or sets the referral chasing behavior. |
| [SearchScope](#searchscope) | Gets or sets the search scope for LDAP queries. |
| [SecureSocketLayer](#securesocketlayer) | Gets or sets a value indicating whether to use SSL for the LDAP connection. |
| [SecurityDescriptorParts](#securitydescriptorparts) | Gets or sets the parts of `nTSecurityDescriptor` requested whenever a search asks for that attribute. Defaults to [`SecurityDescriptor.ReadableParts`](../PenguinConverters.Syntra.ActiveDirectory.Security/SecurityDescriptor.md#readableparts), which any account that may read an object is given. |
| [Timeout](#timeout) | Gets or sets the longest a single request may take. |
| [Username](#username) | Gets or sets the username credential as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md). |
| [Vendor](#vendor) | Gets or sets the LDAP client library the session is carried by. |

<a id="authenticationtype"></a>

### AuthenticationType

Gets or sets the authentication type for the LDAP connection. The Novell client binds with a user name and password whatever this is set to.

```csharp
public AuthType AuthenticationType { get; set; }
```

**Type:** [AuthType](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.authtype "System.DirectoryServices.Protocols.AuthType")

Source: [ActiveDirectory/Connection.cs line 107](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L107)

<a id="basesearchdn"></a>

### BaseSearchDn

Gets or sets the base distinguished name for LDAP searches.

```csharp
public string BaseSearchDn { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [ActiveDirectory/Connection.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L81)

<a id="clientfactory"></a>

### ClientFactory

Gets or sets the function that creates the LDAP client for a vendor. `null` creates the built-in client of the vendor.

```csharp
public Func<LdapClientVendor, ILdapClient>? ClientFactory { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor"), [ILdapClient](../PenguinConverters.Syntra.ActiveDirectory.Ldap/ILdapClient.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.ILdapClient")&gt;?

Source: [ActiveDirectory/Connection.cs line 140](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L140)

<a id="decodersbyname"></a>

### DecodersByName

Gets the decoders keyed by attribute name. A decoder receives every value of the attribute as the bytes the server sent and returns what is surfaced for it.

```csharp
public Dictionary<string, Func<byte[][], object?>> DecodersByName { get; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt;

Source: [ActiveDirectory/Connection.cs line 162](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L162)

<a id="decryptor"></a>

### Decryptor

Gets or sets the Keyra decryptor used to disclose protected credentials. Owned by the synchronization pipeline; never disposed here.

```csharp
public Decryptor? Decryptor { get; set; }
```

**Type:** [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor")?

Source: [ActiveDirectory/Connection.cs line 156](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L156)

<a id="defaultdecoder"></a>

### DefaultDecoder

Gets or sets the decoder applied to an attribute that has none registered by name.

```csharp
public Func<byte[][], object?> DefaultDecoder { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;

Source: [ActiveDirectory/Connection.cs line 167](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L167)

<a id="domaincontrollers"></a>

### DomainControllers

Gets or sets the list of domain controllers. The session is opened against the first.

```csharp
public List<string> DomainControllers { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [ActiveDirectory/Connection.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L86)

<a id="fullyqualifieddnshostname"></a>

### FullyQualifiedDnsHostName

Gets or sets a value indicating whether the first domain controller names one host. `false` lets the Microsoft client on Windows treat the name as a domain and locate one of its domain controllers; the Novell client always connects to the name as given.

```csharp
public bool FullyQualifiedDnsHostName { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Connection.cs line 129](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L129)

<a id="pagesize"></a>

### PageSize

Gets or sets the page size for paged LDAP search results; `0` disables paging.

```csharp
public int PageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Connection.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L96)

<a id="password"></a>

### Password

Gets or sets the password credential as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md).

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

Source: [ActiveDirectory/Connection.cs line 150](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L150)

<a id="port"></a>

### Port

Gets or sets the LDAP port number. Defaults to 636 (LDAPS).

```csharp
public int Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Connection.cs line 91](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L91)

<a id="referralchasingoptions"></a>

### ReferralChasingOptions

Gets or sets the referral chasing behavior.

```csharp
public ReferralChasingOptions ReferralChasingOptions { get; set; }
```

**Type:** [ReferralChasingOptions](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.referralchasingoptions "System.DirectoryServices.Protocols.ReferralChasingOptions")

Source: [ActiveDirectory/Connection.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L117)

<a id="searchscope"></a>

### SearchScope

Gets or sets the search scope for LDAP queries.

```csharp
public SearchScope SearchScope { get; set; }
```

**Type:** [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope")

Source: [ActiveDirectory/Connection.cs line 112](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L112)

<a id="securesocketlayer"></a>

### SecureSocketLayer

Gets or sets a value indicating whether to use SSL for the LDAP connection.

```csharp
public bool SecureSocketLayer { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

Source: [ActiveDirectory/Connection.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L101)

<a id="securitydescriptorparts"></a>

### SecurityDescriptorParts

Gets or sets the parts of `nTSecurityDescriptor` requested whenever a search asks for that attribute. Defaults to [`SecurityDescriptor.ReadableParts`](../PenguinConverters.Syntra.ActiveDirectory.Security/SecurityDescriptor.md#readableparts), which any account that may read an object is given.

```csharp
public SecurityMasks SecurityDescriptorParts { get; set; }
```

**Type:** [SecurityMasks](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.securitymasks "System.DirectoryServices.Protocols.SecurityMasks")

Source: [ActiveDirectory/Connection.cs line 174](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L174)

<a id="timeout"></a>

### Timeout

Gets or sets the longest a single request may take.

```csharp
public TimeSpan Timeout { get; set; }
```

**Type:** [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan")

Source: [ActiveDirectory/Connection.cs line 122](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L122)

<a id="username"></a>

### Username

Gets or sets the username credential as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md).

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

Source: [ActiveDirectory/Connection.cs line 145](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L145)

<a id="vendor"></a>

### Vendor

Gets or sets the LDAP client library the session is carried by.

```csharp
public LdapClientVendor Vendor { get; set; }
```

**Type:** [LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor")

Source: [ActiveDirectory/Connection.cs line 134](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L134)

## Methods

| Name | Description |
|---|---|
| [AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Asynchronously creates a directory object. |
| [AddDecoder(string, Func&lt;byte\[\]\[\], object&gt;)](#adddecoder-system-string-system-func-system-byte-system-object) | Adds or replaces the decoder of one attribute. |
| [Clone()](#clone) | Creates a copy of this [`Connection`](Connection.md) with the same configuration and decoders and a session of its own. |
| [Decode(string, byte\[\]\[\])](#decode-system-string-system-byte) | Decodes every value of an attribute with the decoder registered for it, or with [`Connection.DefaultDecoder`](#defaultdecoder) when none is. |
| [DeleteAsync(string, CancellationToken)](#deleteasync-system-string-system-threading-cancellationtoken) | Asynchronously deletes a directory object. |
| [Dispose()](#dispose) | Closes the session. |
| [DisposeAsync()](#disposeasync) | Asynchronously closes the session. |
| [IsValidCredentialAsync(string, string, CancellationToken)](#isvalidcredentialasync-system-string-system-string-system-threading-cancellationtoken) | Asynchronously validates whether the supplied credentials are accepted by the directory, by binding a separate session with them. |
| [ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)](#modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken) | Asynchronously applies changes to the attributes of one object as a single operation. |
| [OpenAsync(CancellationToken)](#openasync-system-threading-cancellationtoken) | Asynchronously opens the session against the first domain controller and binds, unless it is open already. |
| [ResolveVendor(LdapClientVendor)](#resolvevendor-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor) | Resolves [`LdapClientVendor.Auto`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#auto) to the client used on the current operating system. |
| [RetrieveAsync(string, string\[\], string, bool, CancellationToken)](#retrieveasync-system-string-system-string-system-string-system-boolean-system-threading-cancellationtoken) | Asynchronously streams directory entries matching the specified LDAP filter, with every attribute decoded by the decoder registered for it. An attribute whose values the server returned only in part is completed by range retrieval. |
| [RetrieveAsync(string, string\[\], string, SearchScope, bool, CancellationToken)](#retrieveasync-system-string-system-string-system-string-system-directoryservices-protocols-searchscope-system-boolean-system-threading-cancellationtoken) | Asynchronously streams directory entries matching the specified LDAP filter within an explicit scope, with every attribute decoded by the decoder registered for it. |
| [RetrieveCollectionAttributeAsync(string, string, CancellationToken)](#retrievecollectionattributeasync-system-string-system-string-system-threading-cancellationtoken) | Asynchronously retrieves every value of a multi-valued attribute using range retrieval, however many values the server returns per request. |
| [RetrieveCollectionBytesAsync(string, string, CancellationToken)](#retrievecollectionbytesasync-system-string-system-string-system-threading-cancellationtoken) | Asynchronously retrieves every value of a multi-valued attribute as bytes using range retrieval. |
| [SearchAsync(string, string, SearchScope, IReadOnlyList&lt;string&gt;, bool, CancellationToken)](#searchasync-system-string-system-string-system-directoryservices-protocols-searchscope-system-collections-generic-ireadonlylist-system-string-system-boolean-system-threading-cancellationtoken) | Asynchronously streams the entries matching a search exactly as the server returned them, with every attribute value as bytes. The search is paged by [`Connection.PageSize`](#pagesize); each page is requested when the previous one has been consumed. When `attributesToLoad` names `nTSecurityDescriptor`, the search carries the security descriptor flags control requesting [`Connection.SecurityDescriptorParts`](#securitydescriptorparts). |
| [TryAddRequestAsync(string, IDictionary&lt;string, object&gt;, CancellationToken)](#tryaddrequestasync-system-string-system-collections-generic-idictionary-system-string-system-object-system-threading-cancellationtoken) | Asynchronously attempts to create a new directory object with the specified attributes. |
| [TryAttributeModificationAddAsync(string, string, object, CancellationToken)](#tryattributemodificationaddasync-system-string-system-string-system-object-system-threading-cancellationtoken) | Asynchronously attempts to add a value to an attribute on a directory object. |
| [TryAttributeModificationDeleteAsync(string, string, object, CancellationToken)](#tryattributemodificationdeleteasync-system-string-system-string-system-object-system-threading-cancellationtoken) | Asynchronously attempts to delete a value from an attribute on a directory object. |
| [TryAttributeModificationReplaceAsync(string, string, object, CancellationToken)](#tryattributemodificationreplaceasync-system-string-system-string-system-object-system-threading-cancellationtoken) | Asynchronously attempts to replace the values of an attribute on a directory object. |

<a id="addasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### AddAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Asynchronously creates a directory object.

```csharp
public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the new object. |
| `attributes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](../PenguinConverters.Syntra.ActiveDirectory.Ldap/AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The attributes of the new object. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the creation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the object exists.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server refuses the creation. |

Source: [ActiveDirectory/Connection.cs line 485](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L485)

<a id="adddecoder-system-string-system-func-system-byte-system-object"></a>

### AddDecoder(string, Func&lt;byte\[\]\[\], object&gt;)

Adds or replaces the decoder of one attribute.

```csharp
public Connection AddDecoder(string attributeName, Func<byte[][], object?> decoder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name. |
| `decoder` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The decoder receiving every value of the attribute. |

**Returns:** [Connection](Connection.md "PenguinConverters.Syntra.ActiveDirectory.Connection") - This connection for chaining.

Source: [ActiveDirectory/Connection.cs line 204](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L204)

<a id="clone"></a>

### Clone()

Creates a copy of this [`Connection`](Connection.md) with the same configuration and decoders and a session of its own.

```csharp
public Connection Clone()
```

**Returns:** [Connection](Connection.md "PenguinConverters.Syntra.ActiveDirectory.Connection") - A new [`Connection`](Connection.md) instance with identical settings.

Source: [ActiveDirectory/Connection.cs line 639](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L639)

<a id="decode-system-string-system-byte"></a>

### Decode(string, byte\[\]\[\])

Decodes every value of an attribute with the decoder registered for it, or with [`Connection.DefaultDecoder`](#defaultdecoder) when none is.

```csharp
public object? Decode(string attributeName, byte[][] values)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name. |
| `values` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][] | Every value of the attribute. |

**Returns:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? - What is surfaced for the attribute, or `null` when it holds no value.

Source: [ActiveDirectory/Connection.cs line 678](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L678)

<a id="deleteasync-system-string-system-threading-cancellationtoken"></a>

### DeleteAsync(string, CancellationToken)

Asynchronously deletes a directory object.

```csharp
public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the object to delete. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the deletion. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the object is deleted.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server refuses the deletion. |

Source: [ActiveDirectory/Connection.cs line 504](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L504)

<a id="dispose"></a>

### Dispose()

Closes the session.

```csharp
public void Dispose()
```

Implements: [`IDisposable.Dispose`](https://learn.microsoft.com/dotnet/api/system.idisposable.dispose)

Source: [ActiveDirectory/Connection.cs line 720](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L720)

<a id="disposeasync"></a>

### DisposeAsync()

Asynchronously closes the session.

```csharp
public ValueTask DisposeAsync()
```

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the session is closed.

Implements: [`IAsyncDisposable.DisposeAsync`](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable.disposeasync)

Source: [ActiveDirectory/Connection.cs line 696](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L696)

<a id="isvalidcredentialasync-system-string-system-string-system-threading-cancellationtoken"></a>

### IsValidCredentialAsync(string, string, CancellationToken)

Asynchronously validates whether the supplied credentials are accepted by the directory, by binding a separate session with them.

```csharp
public Task<bool> IsValidCredentialAsync(string username, string password, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `username` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The username to validate. |
| `password` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The password to validate. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - `true` if the credentials are valid; otherwise, `false`.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when no domain controller is configured. |

Source: [ActiveDirectory/Connection.cs line 612](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L612)

<a id="modifyasync-system-string-system-collections-generic-ireadonlylist-penguinconverters-syntra-activedirectory-ldap-attributechange-system-threading-cancellationtoken"></a>

### ModifyAsync(string, IReadOnlyList&lt;AttributeChange&gt;, CancellationToken)

Asynchronously applies changes to the attributes of one object as a single operation.

```csharp
public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the object to modify. |
| `changes` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[AttributeChange](../PenguinConverters.Syntra.ActiveDirectory.Ldap/AttributeChange.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeChange")&gt; | The changes to apply. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the modification. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the changes are applied.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server refuses the modification. |

Source: [ActiveDirectory/Connection.cs line 463](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L463)

<a id="openasync-system-threading-cancellationtoken"></a>

### OpenAsync(CancellationToken)

Asynchronously opens the session against the first domain controller and binds, unless it is open already.

```csharp
public Task OpenAsync(CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task "System.Threading.Tasks.Task") - A task that completes when the session is bound.

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when no domain controller is configured or a protected credential cannot be disclosed. |
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server refuses the connection or the bind. |

Source: [ActiveDirectory/Connection.cs line 224](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L224)

<a id="resolvevendor-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor"></a>

### ResolveVendor(LdapClientVendor)

Resolves [`LdapClientVendor.Auto`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#auto) to the client used on the current operating system.

```csharp
public static LdapClientVendor ResolveVendor(LdapClientVendor vendor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vendor` | [LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor") | The configured vendor. |

**Returns:** [LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor") - `vendor` itself when it names a client; otherwise [`LdapClientVendor.Microsoft`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#microsoft) on Windows and [`LdapClientVendor.Novell`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#novell) elsewhere.

Source: [ActiveDirectory/Connection.cs line 188](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L188)

<a id="retrieveasync-system-string-system-string-system-string-system-boolean-system-threading-cancellationtoken"></a>

### RetrieveAsync(string, string\[\], string, bool, CancellationToken)

Asynchronously streams directory entries matching the specified LDAP filter, with every attribute decoded by the decoder registered for it. An attribute whose values the server returned only in part is completed by range retrieval.

```csharp
public IAsyncEnumerable<IDictionary<string, object?>> RetrieveAsync(string ldapFilter, string[] attributesToLoad, string? baseDn = null, bool showDeleted = false, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ldapFilter` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The LDAP search filter expression. |
| `attributesToLoad` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | The attributes to retrieve for each entry. |
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The base DN for the search. If `null`, [`Connection.BaseSearchDn`](#basesearchdn) is used. |
| `showDeleted` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | If `true`, includes tombstone (deleted) objects in the results. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the search. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; - An asynchronous stream of dictionaries, each representing a directory entry with its attributes.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server fails the search. |

Source: [ActiveDirectory/Connection.cs line 298](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L298)

<a id="retrieveasync-system-string-system-string-system-string-system-directoryservices-protocols-searchscope-system-boolean-system-threading-cancellationtoken"></a>

### RetrieveAsync(string, string\[\], string, SearchScope, bool, CancellationToken)

Asynchronously streams directory entries matching the specified LDAP filter within an explicit scope, with every attribute decoded by the decoder registered for it.

```csharp
public IAsyncEnumerable<IDictionary<string, object?>> RetrieveAsync(string ldapFilter, string[]? attributesToLoad, string baseDn, SearchScope scope, bool showDeleted = false, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ldapFilter` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The LDAP search filter expression. |
| `attributesToLoad` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[]? | The attributes to retrieve for each entry. |
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The base DN for the search. |
| `scope` | [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope") | How far below `baseDn` the search reaches. |
| `showDeleted` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | If `true`, includes tombstone (deleted) objects in the results. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the search. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; - An asynchronous stream of dictionaries, each representing a directory entry with its attributes.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server fails the search. |

Source: [ActiveDirectory/Connection.cs line 322](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L322)

<a id="retrievecollectionattributeasync-system-string-system-string-system-threading-cancellationtoken"></a>

### RetrieveCollectionAttributeAsync(string, string, CancellationToken)

Asynchronously retrieves every value of a multi-valued attribute using range retrieval, however many values the server returns per request.

```csharp
public Task<List<object?>> RetrieveCollectionAttributeAsync(string baseDn, string attribute, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the object. |
| `attribute` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name to retrieve. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; - A list with one decoded element per value.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server fails a request. |

Source: [ActiveDirectory/Connection.cs line 379](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L379)

<a id="retrievecollectionbytesasync-system-string-system-string-system-threading-cancellationtoken"></a>

### RetrieveCollectionBytesAsync(string, string, CancellationToken)

Asynchronously retrieves every value of a multi-valued attribute as bytes using range retrieval.

```csharp
public Task<List<byte[]>> RetrieveCollectionBytesAsync(string baseDn, string attribute, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name of the object. |
| `attribute` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name to retrieve. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the retrieval. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]&gt;&gt; - The values in the order the server returned them.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server fails a request. |

Source: [ActiveDirectory/Connection.cs line 405](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L405)

<a id="searchasync-system-string-system-string-system-directoryservices-protocols-searchscope-system-collections-generic-ireadonlylist-system-string-system-boolean-system-threading-cancellationtoken"></a>

### SearchAsync(string, string, SearchScope, IReadOnlyList&lt;string&gt;, bool, CancellationToken)

Asynchronously streams the entries matching a search exactly as the server returned them, with every attribute value as bytes. The search is paged by [`Connection.PageSize`](#pagesize); each page is requested when the previous one has been consumed. When `attributesToLoad` names `nTSecurityDescriptor`, the search carries the security descriptor flags control requesting [`Connection.SecurityDescriptorParts`](#securitydescriptorparts).

```csharp
public IAsyncEnumerable<SearchEntry> SearchAsync(string baseDn, string ldapFilter, SearchScope scope, IReadOnlyList<string>? attributesToLoad, bool showDeleted = false, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The distinguished name the search starts at; empty addresses the RootDSE. |
| `ldapFilter` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The LDAP search filter. |
| `scope` | [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope") | How far below `baseDn` the search reaches. |
| `attributesToLoad` | [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;? | The attributes to return; `null` or empty returns every user attribute. |
| `showDeleted` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | If `true`, includes tombstone (deleted) objects in the results. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the search. |

**Returns:** [IAsyncEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.iasyncenumerable-1 "System.Collections.Generic.IAsyncEnumerable<T>")&lt;[SearchEntry](../PenguinConverters.Syntra.ActiveDirectory.Ldap/SearchEntry.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.SearchEntry")&gt; - An asynchronous stream of entries.

**Exceptions**

| Exception | Condition |
|---|---|
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the server fails the search. |

Source: [ActiveDirectory/Connection.cs line 244](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L244)

<a id="tryaddrequestasync-system-string-system-collections-generic-idictionary-system-string-system-object-system-threading-cancellationtoken"></a>

### TryAddRequestAsync(string, IDictionary&lt;string, object&gt;, CancellationToken)

Asynchronously attempts to create a new directory object with the specified attributes.

```csharp
public Task<bool> TryAddRequestAsync(string distinguishedName, IDictionary<string, object> attributes, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the new object. |
| `attributes` | [IDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.idictionary-2 "System.Collections.Generic.IDictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | The attributes to set on the new object; each value is text, bytes, or a sequence of those. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the creation. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - `true` if the object was created successfully; otherwise, `false`.

Source: [ActiveDirectory/Connection.cs line 576](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L576)

<a id="tryattributemodificationaddasync-system-string-system-string-system-object-system-threading-cancellationtoken"></a>

### TryAttributeModificationAddAsync(string, string, object, CancellationToken)

Asynchronously attempts to add a value to an attribute on a directory object.

```csharp
public Task<bool> TryAttributeModificationAddAsync(string distinguishedName, string attributeName, object value, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the object to modify. |
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the attribute to add to. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") | The value to add, or a sequence of values, each text or bytes. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the modification. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - `true` if the modification succeeded; otherwise, `false`.

Source: [ActiveDirectory/Connection.cs line 539](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L539)

<a id="tryattributemodificationdeleteasync-system-string-system-string-system-object-system-threading-cancellationtoken"></a>

### TryAttributeModificationDeleteAsync(string, string, object, CancellationToken)

Asynchronously attempts to delete a value from an attribute on a directory object.

```csharp
public Task<bool> TryAttributeModificationDeleteAsync(string distinguishedName, string attributeName, object value, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the object to modify. |
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the attribute to delete from. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") | The value to remove, or a sequence of values, each text or bytes. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the modification. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - `true` if the modification succeeded; otherwise, `false`.

Source: [ActiveDirectory/Connection.cs line 557](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L557)

<a id="tryattributemodificationreplaceasync-system-string-system-string-system-object-system-threading-cancellationtoken"></a>

### TryAttributeModificationReplaceAsync(string, string, object, CancellationToken)

Asynchronously attempts to replace the values of an attribute on a directory object.

```csharp
public Task<bool> TryAttributeModificationReplaceAsync(string distinguishedName, string attributeName, object value, CancellationToken cancellationToken = default(CancellationToken))
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `distinguishedName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The DN of the object to modify. |
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the attribute to replace. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") | The new value, or a sequence of values, each text or bytes. |
| `cancellationToken` | [CancellationToken](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtoken "System.Threading.CancellationToken") | A token to signal cancellation of the modification. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")&gt; - `true` if the modification succeeded; otherwise, `false`.

Source: [ActiveDirectory/Connection.cs line 521](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Connection.cs#L521)
