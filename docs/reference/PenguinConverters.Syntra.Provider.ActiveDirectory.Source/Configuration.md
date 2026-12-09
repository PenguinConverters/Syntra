# PenguinConverters.Syntra.Provider.ActiveDirectory.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.ActiveDirectory.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md)  
Source: [Provider.ActiveDirectory/Source/Configuration.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L11)

Configuration settings for the Active Directory source provider. Defines LDAP connection parameters, search filters, and authentication options.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Fields

| Name | Description |
|---|---|
| [DefaultDomainControllerFailoverHours](#defaultdomaincontrollerfailoverhours) | Default number of hours the domain controller of the previous run is waited for before another one is selected. |
| [DefaultLdapFilterDeleted](#defaultldapfilterdeleted) | Default LDAP filter for deleted objects. |
| [DefaultPageSize](#defaultpagesize) | Default LDAP page size for paged result queries. |
| [DefaultPort](#defaultport) | Default LDAP port for SSL connections. |
| [LdapFilterDeletedPattern](#ldapfilterdeletedpattern) | LDAP filter pattern restricting a filter to deleted objects. |

<a id="defaultdomaincontrollerfailoverhours"></a>

### DefaultDomainControllerFailoverHours

Default number of hours the domain controller of the previous run is waited for before another one is selected.

```csharp
public const int DefaultDomainControllerFailoverHours = 48
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 39](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L39)

<a id="defaultldapfilterdeleted"></a>

### DefaultLdapFilterDeleted

Default LDAP filter for deleted objects.

```csharp
public const string DefaultLdapFilterDeleted = "isDeleted=*"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L23)

<a id="defaultpagesize"></a>

### DefaultPageSize

Default LDAP page size for paged result queries.

```csharp
public const int DefaultPageSize = 300
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 33](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L33)

<a id="defaultport"></a>

### DefaultPort

Default LDAP port for SSL connections.

```csharp
public const int DefaultPort = 636
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L18)

<a id="ldapfilterdeletedpattern"></a>

### LdapFilterDeletedPattern

LDAP filter pattern restricting a filter to deleted objects.

```csharp
public const string LdapFilterDeletedPattern = "(&({0})(isDeleted=*))"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L28)

## Properties

| Name | Description |
|---|---|
| [Attributes](#attributes) | Gets or sets the per-attribute overrides of what the directory schema declares, keyed by attribute name. An override decides whether an attribute is surfaced as a scalar or as an array, and which type its values are cast to. |
| [AuthType](#authtype) | Gets or sets the LDAP authentication type (Negotiate, Basic, etc.). Defaults to `Negotiate`. The Novell client binds with user name and password whatever this is set to. |
| [BaseDN](#basedn) | Gets or sets the base distinguished name for LDAP queries. |
| [Children](#children) | Gets or sets the levels read for each object of the search. When it is set, the values of those levels are streamed and the objects themselves are not. |
| [Delta](#delta) | Gets or sets a value indicating whether delta synchronization is enabled. When `true`, only objects changed since the last synchronization are retrieved. Defaults to `false`. |
| [DeltaDeletions](#deltadeletions) | Gets or sets a value indicating whether a delta run also reports the objects deleted since the previous run, read from the deleted objects container of the domain. The account needs permission to read that container. A full run reports no deletions; the consumer reconciles them. Defaults to `false`. |
| [DomainControllerFailoverHours](#domaincontrollerfailoverhours) | Gets or sets the number of hours the domain controller of the previous run is waited for. A delta continues only on the domain controller that issued its watermark. While that domain controller cannot be found and the last successful synchronization is younger than this, a run fails and the state is kept. Once it is older, the state is discarded, a domain controller is selected anew and the run is a full pass. `0` selects anew at once. Defaults to `48`. |
| [LdapClientVendor](#ldapclientvendor) | Gets or sets the LDAP client library: `Auto`, `Microsoft` or `Novell`. `Auto` uses the Microsoft client on Windows and the Novell client on Linux and Unix. Defaults to `Auto`. |
| [LdapFilter](#ldapfilter) | Gets or sets the LDAP search filter selecting the objects to synchronize. It is required: a search without one would read every object below [`Configuration.BaseDN`](#basedn). |
| [LdapFilterDeleted](#ldapfilterdeleted) | Gets or sets the LDAP search filter selecting deleted objects when [`Configuration.DeltaDeletions`](#deltadeletions) is enabled. A filter that does not mention `isDeleted` is restricted to deleted objects. A tombstone keeps only a few attributes, so a filter on `objectCategory` matches none; filter on `objectClass` instead. Defaults to `isDeleted=*`. |
| [PageSize](#pagesize) | Gets or sets the LDAP query page size. Defaults to `300`. |
| [Password](#password) | Gets or sets the LDAP password credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [Port](#port) | Gets or sets the TCP port for the LDAP connection. Defaults to `636` (LDAPS). |
| [Properties](#properties) | Gets or sets what the objects of the search declare: values added to each object and handed to the levels below it, which see nothing of an object except what is declared here. |
| [PropertiesToLoad](#propertiestoload) | Gets or sets the attributes loaded for each object, in place of what would be loaded otherwise: the attributes the consumer asks for, and those [`Configuration.Properties`](#properties) is made from. Leave it unset unless the search must load something neither refers to. |
| [SearchScope](#searchscope) | Gets or sets the LDAP search scope (Base, OneLevel, Subtree). Defaults to `Subtree`. |
| [SecureSocketLayer](#securesocketlayer) | Gets or sets a value indicating whether SSL is enabled on the LDAP connection. Defaults to `true`. |
| [ServerName](#servername) | Gets or sets the fully qualified domain name of the LDAP server, or of the domain, which resolves to every domain controller behind it. |
| [TimeoutSeconds](#timeoutseconds) | Gets or sets the longest a single LDAP request may take, in seconds. Defaults to `600`. |
| [Username](#username) | Gets or sets the LDAP username credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |

<a id="attributes"></a>

### Attributes

Gets or sets the per-attribute overrides of what the directory schema declares, keyed by attribute name. An override decides whether an attribute is surfaced as a scalar or as an array, and which type its values are cast to.

```csharp
public Dictionary<string, AttributeOverride>? Attributes { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [AttributeOverride](../PenguinConverters.Syntra.ActiveDirectory/AttributeOverride.md "PenguinConverters.Syntra.ActiveDirectory.AttributeOverride")&gt;?

**Example**

{ description: { MultiValue: false } }

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 174](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L174)

<a id="authtype"></a>

### AuthType

Gets or sets the LDAP authentication type (Negotiate, Basic, etc.). Defaults to `Negotiate`. The Novell client binds with user name and password whatever this is set to.

```csharp
public string AuthType { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Negotiate

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 126](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L126)

<a id="basedn"></a>

### BaseDN

Gets or sets the base distinguished name for LDAP queries.

```csharp
public string? BaseDN { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"DC=contoso,DC=com"

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 49](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L49)

<a id="children"></a>

### Children

Gets or sets the levels read for each object of the search. When it is set, the values of those levels are streamed and the objects themselves are not.

```csharp
public List<Child>? Children { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[Child](Child.md "PenguinConverters.Syntra.Provider.ActiveDirectory.Source.Child")&gt;?

**Example**

\[ { Property: member } \]

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 201](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L201)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether delta synchronization is enabled. When `true`, only objects changed since the last synchronization are retrieved. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 111](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L111)

<a id="deltadeletions"></a>

### DeltaDeletions

Gets or sets a value indicating whether a delta run also reports the objects deleted since the previous run, read from the deleted objects container of the domain. The account needs permission to read that container. A full run reports no deletions; the consumer reconciles them. Defaults to `false`.

```csharp
public bool DeltaDeletions { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L89)

<a id="domaincontrollerfailoverhours"></a>

### DomainControllerFailoverHours

Gets or sets the number of hours the domain controller of the previous run is waited for. A delta continues only on the domain controller that issued its watermark. While that domain controller cannot be found and the last successful synchronization is younger than this, a run fails and the state is kept. Once it is older, the state is discarded, a domain controller is selected anew and the run is a full pass. `0` selects anew at once. Defaults to `48`.

```csharp
public int DomainControllerFailoverHours { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

48

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 159](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L159)

<a id="ldapclientvendor"></a>

### LdapClientVendor

Gets or sets the LDAP client library: `Auto`, `Microsoft` or `Novell`. `Auto` uses the Microsoft client on Windows and the Novell client on Linux and Unix. Defaults to `Auto`.

```csharp
public string LdapClientVendor { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Auto

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 134](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L134)

<a id="ldapfilter"></a>

### LdapFilter

Gets or sets the LDAP search filter selecting the objects to synchronize. It is required: a search without one would read every object below [`Configuration.BaseDN`](#basedn).

```csharp
public string? LdapFilter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"(objectCategory=group)"

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L70)

<a id="ldapfilterdeleted"></a>

### LdapFilterDeleted

Gets or sets the LDAP search filter selecting deleted objects when [`Configuration.DeltaDeletions`](#deltadeletions) is enabled. A filter that does not mention `isDeleted` is restricted to deleted objects. A tombstone keeps only a few attributes, so a filter on `objectCategory` matches none; filter on `objectClass` instead. Defaults to `isDeleted=*`.

```csharp
public string LdapFilterDeleted { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"(objectClass=group)"

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L80)

<a id="pagesize"></a>

### PageSize

Gets or sets the LDAP query page size. Defaults to `300`.

```csharp
public int PageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

300

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L141)

<a id="password"></a>

### Password

Gets or sets the LDAP password credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 103](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L103)

<a id="port"></a>

### Port

Gets or sets the TCP port for the LDAP connection. Defaults to `636` (LDAPS).

```csharp
public int Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

636

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L63)

<a id="properties"></a>

### Properties

Gets or sets what the objects of the search declare: values added to each object and handed to the levels below it, which see nothing of an object except what is declared here.

```csharp
public SortedList<string, object>? Properties { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Remarks**

A value written as `<%attribute%>` is that attribute of the object, or a setting of the connector written as `<%Source:Name%>`. A text with placeholders in it is composed from them. Any other value is a constant.

**Example**

{ objectGUID: "&lt;%objectGUID%&gt;", domain: "&lt;%Source:ServerName%&gt;" }

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 194](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L194)

<a id="propertiestoload"></a>

### PropertiesToLoad

Gets or sets the attributes loaded for each object, in place of what would be loaded otherwise: the attributes the consumer asks for, and those [`Configuration.Properties`](#properties) is made from. Leave it unset unless the search must load something neither refers to.

```csharp
public List<string>? PropertiesToLoad { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

\[ objectGUID, sAMAccountName, mail \]

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 182](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L182)

<a id="searchscope"></a>

### SearchScope

Gets or sets the LDAP search scope (Base, OneLevel, Subtree). Defaults to `Subtree`.

```csharp
public string SearchScope { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Subtree

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 118](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L118)

<a id="securesocketlayer"></a>

### SecureSocketLayer

Gets or sets a value indicating whether SSL is enabled on the LDAP connection. Defaults to `true`.

```csharp
public bool SecureSocketLayer { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 166](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L166)

<a id="servername"></a>

### ServerName

Gets or sets the fully qualified domain name of the LDAP server, or of the domain, which resolves to every domain controller behind it.

```csharp
public string? ServerName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

contoso.com

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 56](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L56)

<a id="timeoutseconds"></a>

### TimeoutSeconds

Gets or sets the longest a single LDAP request may take, in seconds. Defaults to `600`.

```csharp
public int TimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

600

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 148](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L148)

<a id="username"></a>

### Username

Gets or sets the LDAP username credential. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.ActiveDirectory/Source/Configuration.cs#L96)
