# PenguinConverters.Syntra.Provider.ActiveDirectory.Provider class

Namespace: [PenguinConverters.Syntra.Provider.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md)  
Source: [Provider.ActiveDirectory/Provider.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L36)

Active Directory source provider that retrieves entities via LDAP. Supports full synchronization with configurable search filters and delta synchronization using USN change tracking: a stored watermark, and nothing else, decides whether a run is a delta or a full pass. When a level below the objects is configured, the provider streams the values of that attribute instead of the objects, sourcing their changes from value-level replication metadata.

```csharp
public class Provider : Provider, IAsyncDisposable
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IAsyncDisposable](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable "System.IAsyncDisposable")  

## Remarks

Attribute values are cast to the type and shape the directory schema declares: an attribute the schema declares single-valued is surfaced as a scalar, one it declares multi-valued as an array. [`Configuration.Attributes`](../PenguinConverters.Syntra.Provider.ActiveDirectory.Source/Configuration.md#attributes) and [`Provider.AddAttributeDecoder`](#addattributedecoder-system-string-system-func-system-byte-system-object) override the schema per attribute. A retrieval that cannot be completed throws. It never ends as though the result were complete, because a consumer reconciling deletions would take every object it was not shown for deleted.

## Fields

| Name | Description |
|---|---|
| [LdapBindAttribute](#ldapbindattribute) | The distinguishedName attribute used as the bind attribute. |
| [LdapDeletedObjectsContainerPattern](#ldapdeletedobjectscontainerpattern) | The pattern addressing the deleted objects container of a naming context by its well-known GUID. |
| [LdapDnsHostNameAttribute](#ldapdnshostnameattribute) | The dNSHostName attribute of a domain controller. |
| [LdapFilterPatternChanged](#ldapfilterpatternchanged) | LDAP filter pattern for delta sync using uSNChanged attribute. |
| [LdapFilterPatternDeleted](#ldapfilterpatterndeleted) | LDAP filter pattern restricting a filter to deleted objects. |
| [LdapFilterPatternObject](#ldapfilterpatternobject) | LDAP filter used for base-scoped lookups of a single object. |
| [LdapHighestCommittedUsnAttribute](#ldaphighestcommittedusnattribute) | The RootDSE attribute holding the highest USN committed on the domain controller. |
| [LdapIsDeletedAttribute](#ldapisdeletedattribute) | The attribute marking an object as deleted. |
| [LdapLastKnownParentAttribute](#ldaplastknownparentattribute) | The attribute a tombstone keeps to name the container the object was deleted from. |
| [LdapObjectGuidAttribute](#ldapobjectguidattribute) | The objectGUID attribute used to identify a domain controller across sync runs. |
| [LdapServerNameAttribute](#ldapservernameattribute) | The RootDSE attribute holding the distinguished name of the server object of the domain controller answering the query. |
| [LdapUsnChangedAttribute](#ldapusnchangedattribute) | The uSNChanged attribute name. |
| [LdapUsnCreatedAttribute](#ldapusncreatedattribute) | The uSNCreated attribute name. |
| [PermissionAccessControlType](#permissionaccesscontroltype) | The property stating whether a right is granted or denied: `Allow` or `Deny`. |
| [PermissionAccessRight](#permissionaccessright) | The property holding the name of a right: one access right, `GenericAll` or `Owner`. |
| [PermissionInheritanceType](#permissioninheritancetype) | The property naming the objects a right applies to: `None`, `All`, `Descendents`, `SelfAndChildren` or `Children`. |
| [PermissionInheritedObjectType](#permissioninheritedobjecttype) | The property holding the GUID of the class of the objects below a right applies to, all zeros for every class. |
| [PermissionInheritedObjectTypeName](#permissioninheritedobjecttypename) | The property holding the name of the class of the objects below a right applies to, `null` for every class or unknown. |
| [PermissionIsInherited](#permissionisinherited) | The property stating whether a right was inherited from an object above. |
| [PermissionObjectType](#permissionobjecttype) | The property holding the GUID a right is limited to, all zeros when it is not limited. |
| [PermissionObjectTypeName](#permissionobjecttypename) | The property holding the name of the GUID a right is limited to, `null` when it is not limited or unknown. |
| [PermissionSecurityAttribute](#permissionsecurityattribute) | The property naming the attribute of security descriptor syntax a right was read from. |
| [PermissionTrusteeSid](#permissiontrusteesid) | The property holding the security identifier a right is given to. |
| [ProbeTimeoutSeconds](#probetimeoutseconds) | The longest a request may take while domain controllers are probed, in seconds. |
| [SourceFactDomainController](#sourcefactdomaincontroller) | The name, within the source scope, of the domain controller the run selected. |

<a id="ldapbindattribute"></a>

### LdapBindAttribute

The distinguishedName attribute used as the bind attribute.

```csharp
public const string LdapBindAttribute = "distinguishedName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 53](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L53)

<a id="ldapdeletedobjectscontainerpattern"></a>

### LdapDeletedObjectsContainerPattern

The pattern addressing the deleted objects container of a naming context by its well-known GUID.

```csharp
public const string LdapDeletedObjectsContainerPattern = "<WKGUID=18E2EA80684F11D2B9AA00C04F79F805,{0}>"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L105)

<a id="ldapdnshostnameattribute"></a>

### LdapDnsHostNameAttribute

The dNSHostName attribute of a domain controller.

```csharp
public const string LdapDnsHostNameAttribute = "dNSHostName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 84](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L84)

<a id="ldapfilterpatternchanged"></a>

### LdapFilterPatternChanged

LDAP filter pattern for delta sync using uSNChanged attribute.

```csharp
public const string LdapFilterPatternChanged = "(&({0})(uSNChanged>={1}))"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 43](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L43)

<a id="ldapfilterpatterndeleted"></a>

### LdapFilterPatternDeleted

LDAP filter pattern restricting a filter to deleted objects.

```csharp
public const string LdapFilterPatternDeleted = "(&({0})(isDeleted=*))"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 48](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L48)

<a id="ldapfilterpatternobject"></a>

### LdapFilterPatternObject

LDAP filter used for base-scoped lookups of a single object.

```csharp
public const string LdapFilterPatternObject = "(objectClass=*)"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 68](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L68)

<a id="ldaphighestcommittedusnattribute"></a>

### LdapHighestCommittedUsnAttribute

The RootDSE attribute holding the highest USN committed on the domain controller.

```csharp
public const string LdapHighestCommittedUsnAttribute = "highestCommittedUSN"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 79](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L79)

<a id="ldapisdeletedattribute"></a>

### LdapIsDeletedAttribute

The attribute marking an object as deleted.

```csharp
public const string LdapIsDeletedAttribute = "isDeleted"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 99](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L99)

<a id="ldaplastknownparentattribute"></a>

### LdapLastKnownParentAttribute

The attribute a tombstone keeps to name the container the object was deleted from.

```csharp
public const string LdapLastKnownParentAttribute = "lastKnownParent"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L94)

<a id="ldapobjectguidattribute"></a>

### LdapObjectGuidAttribute

The objectGUID attribute used to identify a domain controller across sync runs.

```csharp
public const string LdapObjectGuidAttribute = "objectGUID"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 89](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L89)

<a id="ldapservernameattribute"></a>

### LdapServerNameAttribute

The RootDSE attribute holding the distinguished name of the server object of the domain controller answering the query.

```csharp
public const string LdapServerNameAttribute = "serverName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L74)

<a id="ldapusnchangedattribute"></a>

### LdapUsnChangedAttribute

The uSNChanged attribute name.

```csharp
public const string LdapUsnChangedAttribute = "uSNChanged"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 58](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L58)

<a id="ldapusncreatedattribute"></a>

### LdapUsnCreatedAttribute

The uSNCreated attribute name.

```csharp
public const string LdapUsnCreatedAttribute = "uSNCreated"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L63)

<a id="permissionaccesscontroltype"></a>

### PermissionAccessControlType

The property stating whether a right is granted or denied: `Allow` or `Deny`.

```csharp
public const string PermissionAccessControlType = "accessControlType"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 130](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L130)

<a id="permissionaccessright"></a>

### PermissionAccessRight

The property holding the name of a right: one access right, `GenericAll` or `Owner`.

```csharp
public const string PermissionAccessRight = "accessRight"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 135](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L135)

<a id="permissioninheritancetype"></a>

### PermissionInheritanceType

The property naming the objects a right applies to: `None`, `All`, `Descendents`, `SelfAndChildren` or `Children`.

```csharp
public const string PermissionInheritanceType = "inheritanceType"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 160](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L160)

<a id="permissioninheritedobjecttype"></a>

### PermissionInheritedObjectType

The property holding the GUID of the class of the objects below a right applies to, all zeros for every class.

```csharp
public const string PermissionInheritedObjectType = "inheritedObjectType"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 150](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L150)

<a id="permissioninheritedobjecttypename"></a>

### PermissionInheritedObjectTypeName

The property holding the name of the class of the objects below a right applies to, `null` for every class or unknown.

```csharp
public const string PermissionInheritedObjectTypeName = "inheritedObjectTypeName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 155](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L155)

<a id="permissionisinherited"></a>

### PermissionIsInherited

The property stating whether a right was inherited from an object above.

```csharp
public const string PermissionIsInherited = "isInherited"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 165](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L165)

<a id="permissionobjecttype"></a>

### PermissionObjectType

The property holding the GUID a right is limited to, all zeros when it is not limited.

```csharp
public const string PermissionObjectType = "objectType"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 140](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L140)

<a id="permissionobjecttypename"></a>

### PermissionObjectTypeName

The property holding the name of the GUID a right is limited to, `null` when it is not limited or unknown.

```csharp
public const string PermissionObjectTypeName = "objectTypeName"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 145](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L145)

<a id="permissionsecurityattribute"></a>

### PermissionSecurityAttribute

The property naming the attribute of security descriptor syntax a right was read from.

```csharp
public const string PermissionSecurityAttribute = "securityAttribute"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 120](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L120)

<a id="permissiontrusteesid"></a>

### PermissionTrusteeSid

The property holding the security identifier a right is given to.

```csharp
public const string PermissionTrusteeSid = "trusteeSid"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 125](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L125)

<a id="probetimeoutseconds"></a>

### ProbeTimeoutSeconds

The longest a request may take while domain controllers are probed, in seconds.

```csharp
public const int ProbeTimeoutSeconds = 30
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.ActiveDirectory/Provider.cs line 110](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L110)

<a id="sourcefactdomaincontroller"></a>

### SourceFactDomainController

The name, within the source scope, of the domain controller the run selected.

```csharp
public const string SourceFactDomainController = "DomainController"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.ActiveDirectory/Provider.cs line 115](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L115)

## Properties

| Name | Description |
|---|---|
| [SourceSettings](#sourcesettings) | Gets or sets the synchronization state. |

<a id="sourcesettings"></a>

### SourceSettings

Gets or sets the synchronization state.

```csharp
protected override object? SourceSettings { get; }
```

**Type:** [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?

Overrides: [`Provider.SourceSettings`](../PenguinConverters.Syntra.Core.Source/Provider.md#sourcesettings)

Source: [Provider.ActiveDirectory/Provider.cs line 209](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L209)

## Methods

| Name | Description |
|---|---|
| [AddAttributeDecoder(string, Func&lt;byte\[\]\[\], object&gt;)](#addattributedecoder-system-string-system-func-system-byte-system-object) | Registers the decoder of one attribute. It takes precedence over the directory schema and over [`Configuration.Attributes`](../PenguinConverters.Syntra.Provider.ActiveDirectory.Source/Configuration.md#attributes). |
| [DisposeAsync()](#disposeasync) | Asynchronously closes the LDAP connection. |
| [RetrieveAsync(IEnumerable&lt;string&gt;, CancellationToken)](#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken) | Asynchronously streams entities from the source system, projecting only the specified properties. |
| [TryGetSourceFact(string, out object)](#trygetsourcefact-system-string-system-object) | Resolves a fact about the run that is only known while it runs, such as the server a connector selected. It takes precedence over a setting of the same name. |

<a id="addattributedecoder-system-string-system-func-system-byte-system-object"></a>

### AddAttributeDecoder(string, Func&lt;byte\[\]\[\], object&gt;)

Registers the decoder of one attribute. It takes precedence over the directory schema and over [`Configuration.Attributes`](../PenguinConverters.Syntra.Provider.ActiveDirectory.Source/Configuration.md#attributes).

```csharp
public Provider AddAttributeDecoder(string attributeName, Func<byte[][], object?> decoder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `attributeName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The attribute name. |
| `decoder` | [Func](https://learn.microsoft.com/dotnet/api/system.func-2 "System.Func<T, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[][], [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")?&gt; | The decoder. It receives every value of the attribute as the bytes the server sent and returns what is surfaced for it. |

**Returns:** [Provider](Provider.md "PenguinConverters.Syntra.Provider.ActiveDirectory.Provider") - This provider for chaining.

Source: [Provider.ActiveDirectory/Provider.cs line 243](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L243)

<a id="disposeasync"></a>

### DisposeAsync()

Asynchronously closes the LDAP connection.

```csharp
public ValueTask DisposeAsync()
```

**Returns:** [ValueTask](https://learn.microsoft.com/dotnet/api/system.threading.tasks.valuetask "System.Threading.Tasks.ValueTask") - A task that completes when the connection is closed.

Implements: [`IAsyncDisposable.DisposeAsync`](https://learn.microsoft.com/dotnet/api/system.iasyncdisposable.disposeasync)

Source: [Provider.ActiveDirectory/Provider.cs line 375](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L375)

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

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | Thrown when the provider has no configuration or connection, when no domain controller answers, or when an attribute override is invalid. |
| [DirectoryRequestException](../PenguinConverters.Syntra.ActiveDirectory.Ldap/DirectoryRequestException.md "PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException") | Thrown when the directory fails a request. |

Overrides: [`Provider.RetrieveAsync`](../PenguinConverters.Syntra.Core.Source/Provider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken)

Source: [Provider.ActiveDirectory/Provider.cs line 264](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L264)

<a id="trygetsourcefact-system-string-system-object"></a>

### TryGetSourceFact(string, out object)

Resolves a fact about the run that is only known while it runs, such as the server a connector selected. It takes precedence over a setting of the same name.

```csharp
protected override bool TryGetSourceFact(string name, out object? value)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name within the source scope. |
| `value` | [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")? | When this method returns `true`, the value. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the connector knows the fact.

Overrides: [`Provider.TryGetSourceFact`](../PenguinConverters.Syntra.Core.Source/Provider.md#trygetsourcefact-system-string-system-object)

Source: [Provider.ActiveDirectory/Provider.cs line 1025](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Provider.cs#L1025)
