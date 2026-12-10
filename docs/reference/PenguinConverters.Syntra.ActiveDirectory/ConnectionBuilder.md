# PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/ConnectionBuilder.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L13)

Fluent builder for constructing [`Connection`](Connection.md) instances with a chainable API.

```csharp
public class ConnectionBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ConnectionBuilder  

## Constructors

| Name | Description |
|---|---|
| [ConnectionBuilder()](#ctor) | Initializes a new instance of the [`ConnectionBuilder`](ConnectionBuilder.md) class. |
| [ConnectionBuilder(ILogger)](#ctor-microsoft-extensions-logging-ilogger) | Initializes a new instance of the [`ConnectionBuilder`](ConnectionBuilder.md) class with a logger. |

<a id="ctor"></a>

### ConnectionBuilder()

Initializes a new instance of the [`ConnectionBuilder`](ConnectionBuilder.md) class.

```csharp
public ConnectionBuilder()
```

Source: [ActiveDirectory/ConnectionBuilder.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L26)

<a id="ctor-microsoft-extensions-logging-ilogger"></a>

### ConnectionBuilder(ILogger)

Initializes a new instance of the [`ConnectionBuilder`](ConnectionBuilder.md) class with a logger.

```csharp
public ConnectionBuilder(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger instance for the connection. |

Source: [ActiveDirectory/ConnectionBuilder.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L35)

## Methods

| Name | Description |
|---|---|
| [AddAuthType(AuthType)](#addauthtype-system-directoryservices-protocols-authtype) | Sets the LDAP authentication type. |
| [AddBaseDN(string)](#addbasedn-system-string) | Sets the base distinguished name for LDAP searches. |
| [AddCredentials(Secret, Secret)](#addcredentials-penguinconverters-keyra-settings-secret-penguinconverters-keyra-settings-secret) | Sets the credentials for LDAP authentication. |
| [AddDecoder(string, Func&lt;byte\[\]\[\], object&gt;)](#adddecoder-system-string-system-func-system-byte-system-object) | Adds or replaces the decoder of one attribute, overriding what the schema declares for it. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Sets the Keyra decryptor used to disclose protected credentials. Required whenever the credentials passed to [`ConnectionBuilder.AddCredentials`](#addcredentials-penguinconverters-keyra-settings-secret-penguinconverters-keyra-settings-secret) carry protected values. |
| [AddDomainController(string)](#adddomaincontroller-system-string) | Adds a domain controller hostname or IP address. |
| [AddPort(int)](#addport-system-int32) | Sets the LDAP port number. |
| [AddSchemaDecoders(Dictionary&lt;string, Func&lt;byte\[\]\[\], object&gt;&gt;)](#addschemadecoders-system-collections-generic-dictionary-system-string-system-func-system-byte-system-object) | Adds attribute decoders from a schema provider to the connection. |
| [Build()](#build) | Builds and returns the configured [`Connection`](Connection.md) instance. |
| [SetClientFactory(Func&lt;LdapClientVendor, ILdapClient&gt;)](#setclientfactory-system-func-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor-penguinconverters-syntra-activedirectory-ldap-ildapclient) | Sets the function that creates the LDAP client, replacing the built-in clients. |
| [SetPageSize(int)](#setpagesize-system-int32) | Sets the page size for paged LDAP search results. |
| [SetReferralChasing(ReferralChasingOptions)](#setreferralchasing-system-directoryservices-protocols-referralchasingoptions) | Sets the referral chasing options for the LDAP connection. |
| [SetSearchScope(SearchScope)](#setsearchscope-system-directoryservices-protocols-searchscope) | Sets the search scope for LDAP queries. |
| [SetSecureSocketLayer(bool)](#setsecuresocketlayer-system-boolean) | Enables or disables SSL for the LDAP connection. |
| [SetTimeout(TimeSpan)](#settimeout-system-timespan) | Sets the longest a single request may take. |
| [SetVendor(LdapClientVendor)](#setvendor-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor) | Sets the LDAP client library the session is carried by. |

<a id="addauthtype-system-directoryservices-protocols-authtype"></a>

### AddAuthType(AuthType)

Sets the LDAP authentication type.

```csharp
public ConnectionBuilder AddAuthType(AuthType authType)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `authType` | [AuthType](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.authtype "System.DirectoryServices.Protocols.AuthType") | The authentication type to use. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 95](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L95)

<a id="addbasedn-system-string"></a>

### AddBaseDN(string)

Sets the base distinguished name for LDAP searches.

```csharp
public ConnectionBuilder AddBaseDN(string baseDn)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `baseDn` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The base DN (e.g., `DC=contoso,DC=com`). |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 60](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L60)

<a id="addcredentials-penguinconverters-keyra-settings-secret-penguinconverters-keyra-settings-secret"></a>

### AddCredentials(Secret, Secret)

Sets the credentials for LDAP authentication.

```csharp
public ConnectionBuilder AddCredentials(Secret username, Secret password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `username` | [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret") | The username as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md). |
| `password` | [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret") | The password as a [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md). |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 107](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L107)

<a id="adddecoder-system-string-system-func-system-byte-system-object"></a>

### AddDecoder(string, Func&lt;byte\[\]\[\], object&gt;)

Adds or replaces the decoder of one attribute, overriding what the schema declares for it.

```csharp
public ConnectionBuilder AddDecoder(string attributeName, Func<byte[][], object?> decoder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name. |
| `decoder` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The decoder receiving every value of the attribute. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 148](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L148)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Sets the Keyra decryptor used to disclose protected credentials. Required whenever the credentials passed to [`ConnectionBuilder.AddCredentials`](#addcredentials-penguinconverters-keyra-settings-secret-penguinconverters-keyra-settings-secret) carry protected values.

```csharp
public ConnectionBuilder AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 120](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L120)

<a id="adddomaincontroller-system-string"></a>

### AddDomainController(string)

Adds a domain controller hostname or IP address.

```csharp
public ConnectionBuilder AddDomainController(string domainController)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `domainController` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The domain controller address. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L49)

<a id="addport-system-int32"></a>

### AddPort(int)

Sets the LDAP port number.

```csharp
public ConnectionBuilder AddPort(int port)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `port` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The port number (e.g., 636 for LDAPS, 389 for LDAP). |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 71](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L71)

<a id="addschemadecoders-system-collections-generic-dictionary-system-string-system-func-system-byte-system-object"></a>

### AddSchemaDecoders(Dictionary&lt;string, Func&lt;byte\[\]\[\], object&gt;&gt;)

Adds attribute decoders from a schema provider to the connection.

```csharp
public ConnectionBuilder AddSchemaDecoders(Dictionary<string, Func<byte[][], object?>> decoders)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decoders` | [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt;&gt; | A dictionary mapping attribute names to decoder functions. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 133](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L133)

<a id="build"></a>

### Build()

Builds and returns the configured [`Connection`](Connection.md) instance.

```csharp
public Connection Build()
```

**Returns:** [Connection](Connection.md "PenguinConverters.Syntra.ActiveDirectory.Connection") - A fully configured [`Connection`](Connection.md).

Source: [ActiveDirectory/ConnectionBuilder.cs line 226](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L226)

<a id="setclientfactory-system-func-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor-penguinconverters-syntra-activedirectory-ldap-ildapclient"></a>

### SetClientFactory(Func&lt;LdapClientVendor, ILdapClient&gt;)

Sets the function that creates the LDAP client, replacing the built-in clients.

```csharp
public ConnectionBuilder SetClientFactory(Func<LdapClientVendor, ILdapClient> clientFactory)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `clientFactory` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor"), [ILdapClient](../PenguinConverters.Syntra.ActiveDirectory.Ldap/ILdapClient.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.ILdapClient")&gt; | The function creating a client for a vendor. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 172](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L172)

<a id="setpagesize-system-int32"></a>

### SetPageSize(int)

Sets the page size for paged LDAP search results.

```csharp
public ConnectionBuilder SetPageSize(int pageSize)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `pageSize` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The number of results per page. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 205](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L205)

<a id="setreferralchasing-system-directoryservices-protocols-referralchasingoptions"></a>

### SetReferralChasing(ReferralChasingOptions)

Sets the referral chasing options for the LDAP connection.

```csharp
public ConnectionBuilder SetReferralChasing(ReferralChasingOptions options)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `options` | [ReferralChasingOptions](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.referralchasingoptions "System.DirectoryServices.Protocols.ReferralChasingOptions") | The referral chasing behavior. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 216](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L216)

<a id="setsearchscope-system-directoryservices-protocols-searchscope"></a>

### SetSearchScope(SearchScope)

Sets the search scope for LDAP queries.

```csharp
public ConnectionBuilder SetSearchScope(SearchScope searchScope)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `searchScope` | [SearchScope](https://learn.microsoft.com/dotnet/api/system.directoryservices.protocols.searchscope "System.DirectoryServices.Protocols.SearchScope") | The search scope. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 194](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L194)

<a id="setsecuresocketlayer-system-boolean"></a>

### SetSecureSocketLayer(bool)

Enables or disables SSL for the LDAP connection.

```csharp
public ConnectionBuilder SetSecureSocketLayer(bool useSsl)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `useSsl` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | `true` to enable SSL (LDAPS); `false` for plain LDAP. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L84)

<a id="settimeout-system-timespan"></a>

### SetTimeout(TimeSpan)

Sets the longest a single request may take.

```csharp
public ConnectionBuilder SetTimeout(TimeSpan timeout)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `timeout` | [TimeSpan](https://learn.microsoft.com/dotnet/api/system.timespan "System.TimeSpan") | The request timeout. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 183](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L183)

<a id="setvendor-penguinconverters-syntra-activedirectory-ldap-ldapclientvendor"></a>

### SetVendor(LdapClientVendor)

Sets the LDAP client library the session is carried by.

```csharp
public ConnectionBuilder SetVendor(LdapClientVendor vendor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `vendor` | [LdapClientVendor](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor") | The client library; [`LdapClientVendor.Auto`](../PenguinConverters.Syntra.ActiveDirectory.Ldap/LdapClientVendor.md#auto) selects by operating system. |

**Returns:** [ConnectionBuilder](ConnectionBuilder.md "PenguinConverters.Syntra.ActiveDirectory.ConnectionBuilder") - This builder for chaining.

Source: [ActiveDirectory/ConnectionBuilder.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/ConnectionBuilder.cs#L161)
