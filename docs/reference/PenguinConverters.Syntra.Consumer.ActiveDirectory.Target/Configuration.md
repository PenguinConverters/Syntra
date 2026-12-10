# PenguinConverters.Syntra.Consumer.ActiveDirectory.Target.Configuration class

Namespace: [PenguinConverters.Syntra.Consumer.ActiveDirectory.Target](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Consumer.ActiveDirectory.md)  
Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L11)

Configuration settings for the Active Directory consumer. Defines LDAP connection parameters, how a source entity is matched to a directory object, and what the consumer is allowed to write.

```csharp
public class Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Configuration  

## Fields

| Name | Description |
|---|---|
| [DefaultLdapFilter](#defaultldapfilter) | Default LDAP search filter. |
| [DefaultPageSize](#defaultpagesize) | Default LDAP page size for paged result queries. |
| [DefaultPort](#defaultport) | Default LDAP port for SSL connections. |

<a id="defaultldapfilter"></a>

### DefaultLdapFilter

Default LDAP search filter.

```csharp
public const string DefaultLdapFilter = "(objectClass=*)"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 23](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L23)

<a id="defaultpagesize"></a>

### DefaultPageSize

Default LDAP page size for paged result queries.

```csharp
public const int DefaultPageSize = 300
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 28](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L28)

<a id="defaultport"></a>

### DefaultPort

Default LDAP port for SSL connections.

```csharp
public const int DefaultPort = 636
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 18](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L18)

## Properties

| Name | Description |
|---|---|
| [AuthType](#authtype) | Gets or sets the LDAP authentication type (Negotiate, Basic, etc.). Defaults to `Negotiate`. The Novell client binds with user name and password whatever this is set to. |
| [BaseDN](#basedn) | Gets or sets the base distinguished name of the objects the consumer manages. |
| [Create](#create) | Gets or sets a value indicating whether an object the source delivers and the directory lacks is created. Defaults to `true`. |
| [DeleteObjects](#deleteobjects) | Gets or sets a value indicating whether objects are deleted from the directory: one the source reports as deleted, and, when a full synchronization ends, every object in scope the source did not deliver. Defaults to `false`. |
| [Delta](#delta) | Gets or sets a value indicating whether delta synchronization is enabled. A delta run applies each entity as it arrives and reconciles nothing at the end. Defaults to `false`. |
| [DistinguishedName](#distinguishedname) | Gets or sets the template of the distinguished name a new object is created under, for example `CN=<%displayName%>,OU=Groups,DC=contoso,DC=com`. A property named `distinguishedName` in [`Configuration.Properties`](#properties) serves the same purpose. |
| [KeepCompositeKeys](#keepcompositekeys) | Gets or sets a value indicating whether what the source delivered is tracked and reconciled against the directory when a full synchronization ends. Left unset, every full synchronization is reconciled and no delta. |
| [LdapClientVendor](#ldapclientvendor) | Gets or sets the LDAP client library: `Auto`, `Microsoft` or `Novell`. `Auto` uses the Microsoft client on Windows and the Novell client on Linux and Unix. Defaults to `Auto`. |
| [LdapFilter](#ldapfilter) | Gets or sets the LDAP search filter that scopes the objects the consumer manages. Together with [`Configuration.BaseDN`](#basedn) it is the boundary of every search and of deletion reconciliation. Defaults to `(objectClass=*)`. |
| [ObjectNamespace](#objectnamespace) | Gets or sets the name identifying the synchronization this consumer runs for, as given by `ObjectNamespace` at the root of the job configuration. A value may refer to it as `<%Job:ObjectNamespace%>`. |
| [PageSize](#pagesize) | Gets or sets the LDAP query page size. Defaults to `300`. |
| [Password](#password) | Gets or sets the password credential for LDAP authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |
| [Port](#port) | Gets or sets the TCP port for the LDAP connection. Defaults to `636` (LDAPS). |
| [PrimaryKeys](#primarykeys) | Gets or sets the primary key attributes, each with the value it takes. This is the short form of an entry under [`Configuration.Properties`](#properties) marked as a primary key: nothing written takes the source property named like the attribute, and any other text is a value as [`PropertyDefinition.Value`](PropertyDefinition.md#value) describes it. |
| [Properties](#properties) | Gets or sets the attributes written to the directory, keyed by attribute name. |
| [PropertiesToLoad](#propertiestoload) | Gets or sets additional LDAP attributes to load when searching for existing objects. |
| [SaveDeltaStateOnErrors](#savedeltastateonerrors) | Gets or sets a value indicating whether the delta state of a run that reported errors is stored for the next run. Defaults to `false`: a run with errors keeps the state it started from, so the next delta run reads the same changes again. |
| [SearchScope](#searchscope) | Gets or sets the LDAP search scope (Base, OneLevel, Subtree). Defaults to `Subtree`. |
| [SecureSocketLayer](#securesocketlayer) | Gets or sets a value indicating whether SSL is enabled. Defaults to `true`. |
| [ServerName](#servername) | Gets or sets the fully qualified domain name of the LDAP server. |
| [Thresholds](#thresholds) | Gets or sets the limits on how many values or objects one reconciliation may remove. Keys are `DeletePercent`, the largest share of the values or objects in scope in percent (0 to 100, `10` when not stated), and `DeleteCount`, the largest number; when both apply the stricter one decides. |
| [TimeoutSeconds](#timeoutseconds) | Gets or sets the longest a single LDAP request may take, in seconds. Defaults to `600`. |
| [Update](#update) | Gets or sets a value indicating whether the attributes of an existing object are brought in line with the source. Defaults to `true`. |
| [Username](#username) | Gets or sets the username credential for LDAP authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support. |

<a id="authtype"></a>

### AuthType

Gets or sets the LDAP authentication type (Negotiate, Basic, etc.). Defaults to `Negotiate`. The Novell client binds with user name and password whatever this is set to.

```csharp
public string AuthType { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Negotiate

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 81](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L81)

<a id="basedn"></a>

### BaseDN

Gets or sets the base distinguished name of the objects the consumer manages.

```csharp
public string? BaseDN { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"OU=Groups,DC=contoso,DC=com"

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 38](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L38)

<a id="create"></a>

### Create

Gets or sets a value indicating whether an object the source delivers and the directory lacks is created. Defaults to `true`.

```csharp
public bool Create { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 148](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L148)

<a id="deleteobjects"></a>

### DeleteObjects

Gets or sets a value indicating whether objects are deleted from the directory: one the source reports as deleted, and, when a full synchronization ends, every object in scope the source did not deliver. Defaults to `false`.

```csharp
public bool DeleteObjects { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

false

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 163](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L163)

<a id="delta"></a>

### Delta

Gets or sets a value indicating whether delta synchronization is enabled. A delta run applies each entity as it arrives and reconciles nothing at the end. Defaults to `false`.

```csharp
public bool Delta { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

false

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 125](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L125)

<a id="distinguishedname"></a>

### DistinguishedName

Gets or sets the template of the distinguished name a new object is created under, for example `CN=<%displayName%>,OU=Groups,DC=contoso,DC=com`. A property named `distinguishedName` in [`Configuration.Properties`](#properties) serves the same purpose.

```csharp
public string? DistinguishedName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

"CN=&lt;%displayName%&gt;,OU=Groups,DC=contoso,DC=com"

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L141)

<a id="keepcompositekeys"></a>

### KeepCompositeKeys

Gets or sets a value indicating whether what the source delivered is tracked and reconciled against the directory when a full synchronization ends. Left unset, every full synchronization is reconciled and no delta.

```csharp
public bool? KeepCompositeKeys { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")?

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 133](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L133)

<a id="ldapclientvendor"></a>

### LdapClientVendor

Gets or sets the LDAP client library: `Auto`, `Microsoft` or `Novell`. `Auto` uses the Microsoft client on Windows and the Novell client on Linux and Unix. Defaults to `Auto`.

```csharp
public string LdapClientVendor { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Auto

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L89)

<a id="ldapfilter"></a>

### LdapFilter

Gets or sets the LDAP search filter that scopes the objects the consumer manages. Together with [`Configuration.BaseDN`](#basedn) it is the boundary of every search and of deletion reconciliation. Defaults to `(objectClass=*)`.

```csharp
public string LdapFilter { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"(objectClass=group)"

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L59)

<a id="objectnamespace"></a>

### ObjectNamespace

Gets or sets the name identifying the synchronization this consumer runs for, as given by `ObjectNamespace` at the root of the job configuration. A value may refer to it as `<%Job:ObjectNamespace%>`.

```csharp
public string? ObjectNamespace { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

ActiveDirectory.ManagedGroups

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 171](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L171)

<a id="pagesize"></a>

### PageSize

Gets or sets the LDAP query page size. Defaults to `300`.

```csharp
public int PageSize { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

300

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 103](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L103)

<a id="password"></a>

### Password

Gets or sets the password credential for LDAP authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 73](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L73)

<a id="port"></a>

### Port

Gets or sets the TCP port for the LDAP connection. Defaults to `636` (LDAPS).

```csharp
public int Port { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

636

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 51](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L51)

<a id="primarykeys"></a>

### PrimaryKeys

Gets or sets the primary key attributes, each with the value it takes. This is the short form of an entry under [`Configuration.Properties`](#properties) marked as a primary key: nothing written takes the source property named like the attribute, and any other text is a value as [`PropertyDefinition.Value`](PropertyDefinition.md#value) describes it.

```csharp
public Dictionary<string, string?>? PrimaryKeys { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?&gt;?

**Example**

{ sAMAccountName: "&lt;%mailNickname%&gt;" }

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 180](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L180)

<a id="properties"></a>

### Properties

Gets or sets the attributes written to the directory, keyed by attribute name.

```csharp
public Dictionary<string, PropertyDefinition>? Properties { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [PropertyDefinition](PropertyDefinition.md "PenguinConverters.Syntra.Consumer.ActiveDirectory.Target.PropertyDefinition")&gt;?

**Example**

{ sAMAccountName: { Value: "&lt;%mailNickname%&gt;", PrimaryKey: true }, description: { Value: "&lt;%description%&gt;" } }

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 186](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L186)

<a id="propertiestoload"></a>

### PropertiesToLoad

Gets or sets additional LDAP attributes to load when searching for existing objects.

```csharp
public List<string>? PropertiesToLoad { get; set; }
```

**Type:** [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1 "System.Collections.Generic.List<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

\[ member, managedBy \]

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 217](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L217)

<a id="savedeltastateonerrors"></a>

### SaveDeltaStateOnErrors

Gets or sets a value indicating whether the delta state of a run that reported errors is stored for the next run. Defaults to `false`: a run with errors keeps the state it started from, so the next delta run reads the same changes again.

```csharp
public bool SaveDeltaStateOnErrors { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Remarks**

The host reads this setting, not the connector. When it is on, an object that failed to be written is not read again by the next delta run. A state the source withdrew because its own read failed, and the state of a run that stopped with an exception, are never stored.

**Example**

false

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 211](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L211)

<a id="searchscope"></a>

### SearchScope

Gets or sets the LDAP search scope (Base, OneLevel, Subtree). Defaults to `Subtree`.

```csharp
public string SearchScope { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

Subtree

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 96](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L96)

<a id="securesocketlayer"></a>

### SecureSocketLayer

Gets or sets a value indicating whether SSL is enabled. Defaults to `true`.

```csharp
public bool SecureSocketLayer { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L117)

<a id="servername"></a>

### ServerName

Gets or sets the fully qualified domain name of the LDAP server.

```csharp
public string? ServerName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

dc01.contoso.com

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L44)

<a id="thresholds"></a>

### Thresholds

Gets or sets the limits on how many values or objects one reconciliation may remove. Keys are `DeletePercent`, the largest share of the values or objects in scope in percent (0 to 100, `10` when not stated), and `DeleteCount`, the largest number; when both apply the stricter one decides.

```csharp
public Dictionary<string, int>? Thresholds { get; set; }
```

**Type:** [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2 "System.Collections.Generic.Dictionary<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt;?

**Remarks**

When a reconciliation would remove more, nothing is removed and the run is recorded as failed.

**Example**

{ DeletePercent: 10 }

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 198](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L198)

<a id="timeoutseconds"></a>

### TimeoutSeconds

Gets or sets the longest a single LDAP request may take, in seconds. Defaults to `600`.

```csharp
public int TimeoutSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

600

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 110](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L110)

<a id="update"></a>

### Update

Gets or sets a value indicating whether the attributes of an existing object are brought in line with the source. Defaults to `true`.

```csharp
public bool Update { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 155](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L155)

<a id="username"></a>

### Username

Gets or sets the username credential for LDAP authentication. Uses [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md) for optional Keyra encryption support.

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L66)

## Methods

| Name | Description |
|---|---|
| [ApplyPrimaryKeys()](#applyprimarykeys) | Carries the entries of [`Configuration.PrimaryKeys`](#primarykeys) over into [`Configuration.Properties`](#properties), so that both forms of stating a key are read the same way. An attribute stated in both keeps what [`Configuration.Properties`](#properties) says about it and becomes a primary key. |

<a id="applyprimarykeys"></a>

### ApplyPrimaryKeys()

Carries the entries of [`Configuration.PrimaryKeys`](#primarykeys) over into [`Configuration.Properties`](#properties), so that both forms of stating a key are read the same way. An attribute stated in both keeps what [`Configuration.Properties`](#properties) says about it and becomes a primary key.

```csharp
public void ApplyPrimaryKeys()
```

Source: [Consumer.ActiveDirectory/Target/Configuration.cs line 228](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.ActiveDirectory/Target/Configuration.cs#L228)
