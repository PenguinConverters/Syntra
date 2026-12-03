# Syntra - Active Directory Connector

Three projects make up the Active Directory connector:

| Project | Role |
|---|---|
| `ActiveDirectory` | LDAP library: connection, paged search, range retrieval, schema casting, writes |
| `Provider.ActiveDirectory` | Source connector: objects or the values of an attribute, full and delta |
| `Consumer.ActiveDirectory` | Destination connector: creates and updates objects, maintains memberships |

## LDAP client per operating system

The library talks to the directory through one of two LDAP clients behind a common interface
(`ILdapClient`), selected by `LdapClientVendor`:

| Value | Client | Binds as | LDAPS |
|---|---|---|---|
| `Auto` (default) | `Microsoft` on Windows, `Novell` on Linux and Unix | | |
| `Microsoft` | `System.DirectoryServices.Protocols` | Negotiate / Kerberos, including the service account when no user name is configured | Through the native LDAP library of the operating system |
| `Novell` | `Novell.Directory.Ldap.NETStandard` (managed) | User name and password only | Through the .NET TLS stack, validated against the trust store of the operating system |

A host on Linux or Unix therefore needs no native LDAP library and no setting to reach a domain
controller over LDAPS, but it does need `Username` and `Password`: the Novell client cannot bind
as the account the process runs under. `AuthType` is ignored by the Novell client. Give the user
name in a form a simple bind accepts - `user@corp.example.com` or `CORP\user`.

Setting `LdapClientVendor: Microsoft` on Linux or `Novell` on Windows forces the other client.

## Provider

```yaml
Source:
  Type: "PenguinConverters.Syntra.Provider.ActiveDirectory"
  ServerName: "corp.example.com"          # a domain controller, or the domain
  BaseDN: "DC=corp,DC=example,DC=com"
  Port: 636
  SecureSocketLayer: true
  LdapFilter: "(&(objectCategory=person)(objectClass=user))"
  SearchScope: Subtree                    # Base | OneLevel | Subtree
  AuthType: Negotiate
  LdapClientVendor: Auto                  # Auto | Microsoft | Novell
  PageSize: 300
  TimeoutSeconds: 600
  DomainControllerFailoverHours: 48
  Username: { Value: "svc-syntra@corp.example.com" }
  Password: { Value: "<ciphertext>", Protected: true }
  DeltaDeletions: false
  LdapFilterDeleted: "(objectClass=user)"
  Attributes:
    description: { MultiValue: false }
    lastLogonTimestamp: { Type: FileTime }
```

### Domain controller selection

What `ServerName` is decides how the first run selects its domain controller:

| `ServerName` is | Recognised by | The first run uses |
|---|---|---|
| a domain, `corp.example.com` | the service records `_ldap._tcp.dc._msdcs.<name>` | the domain controller the directory recommends for the site of this host |
| a name of several hosts, `ldap.corp.example.com` | several addresses | the first host that answers |
| one host, `dc01.corp.example.com` | one address | that domain controller |

For a domain, the Microsoft client on Windows leaves the choice to the domain controller locator
of the operating system. Everywhere else the provider takes the same steps itself: it tries the
registered domain controllers in the order of their service records, asks the first that answers
which site the directory assigns to the address of this host (an LDAP ping), and then tries the
domain controllers registered for that site under `_ldap._tcp.<site>._sites.dc._msdcs.<name>`.
When the directory assigns no site, or no domain controller of the site answers, the first that
answered is used.

The `objectGUID` of the server object of the selected domain controller, its
`highestCommittedUSN` and the time of the run are stored in the synchronization state. A USN is
only meaningful on the domain controller that issued it, so every following run searches that
domain controller and no other. It is recognised by the `objectGUID`, not by its name: a renamed
domain controller is still the same one, and one rebuilt under the old name is not.

When the domain controller of the previous run cannot be found among those behind `ServerName`:

| Last successful run | The run |
|---|---|
| younger than `DomainControllerFailoverHours` (default `48`) | fails; the state is kept and the next run tries again |
| older, or of unknown age | discards the state, selects a domain controller as a first run does, and is a full pass |

`DomainControllerFailoverHours: 0` selects anew at once. When `ServerName` names one host and
that host is not the domain controller of the previous run, it is adopted at once with a full
pass: there is nothing to wait for.

### Full and delta

A run is a delta when the provider is handed the state of a previous run; otherwise it is a full
pass. A delta searches `(&(<LdapFilter>)(uSNChanged>=<watermark>))`. Every entity is classified
`Created` when its `uSNCreated` is at or above the watermark and `Updated` otherwise.

A retrieval that cannot be completed throws. It never ends as though the result were complete,
because a consumer reconciling deletions would take every object it was not shown for deleted. The
state is not updated by a failed run.

### Deleted objects

A full pass reports no deletions; the consumer reconciles them. A delta reports them only when
`DeltaDeletions: true`. It then searches the deleted objects container of the domain with
`(&(<LdapFilterDeleted>)(isDeleted=*)(uSNChanged>=<watermark>))` and returns each tombstone in the
`Deleted` state. The account needs permission to read that container, which a domain grants to
administrators only unless it is delegated.

A tombstone keeps few attributes. `objectCategory` is not among them, so write
`LdapFilterDeleted` against `objectClass`. A tombstone is no longer below the container it was
deleted from; one whose `lastKnownParent` lies outside `BaseDN` is passed over. Identify rows by
`objectGUID` on the consumer side, since the distinguished name of a tombstone is not the one the
object had.

### Attribute casting

The provider reads the directory schema once per run and casts every attribute by what the schema
declares:

| `attributeSyntax` | Surfaced as |
|---|---|
| `2.5.5.8` Boolean | `bool` |
| `2.5.5.9` Integer, Enumeration | `int` |
| `2.5.5.16` Large integer | `long` |
| `2.5.5.11` UTC / generalized time | UTC `DateTime` |
| `2.5.5.17` SID | `S-1-…` text |
| `2.5.5.10` Octet string, `2.5.5.15` security descriptor | Base64 text |
| everything else | text |

`objectGUID` is surfaced as GUID text. An attribute the schema declares single-valued is a
scalar; one it declares multi-valued is always an array, also when an object holds one value. That
keeps the type of a property the same from object to object.

`Attributes` overrides the schema per attribute:

| Setting | Effect |
|---|---|
| `MultiValue: false` | Surface the first value of a multi-valued attribute as a scalar |
| `MultiValue: true` | Surface a single-valued attribute as an array |
| `Type` | `String`, `Boolean`, `Integer`, `LargeInteger`, `DateTime`, `FileTime`, `Guid`, `Sid`, `Base64`, `Bytes` |

`FileTime` turns the 64-bit timestamps of `lastLogonTimestamp`, `pwdLastSet` or `accountExpires`
into a UTC `DateTime`, and the values that mean never into `null`.

A host that needs more than a type and a shape registers a function. It receives every value of
the attribute as the bytes the server sent, and takes precedence over the schema and over
`Attributes`:

```csharp
provider.AddAttributeDecoder("proxyAddresses", values => values
    .Select(value => Encoding.UTF8.GetString(value))
    .FirstOrDefault(address => address.StartsWith("SMTP:", StringComparison.Ordinal))?[5..]);
```

`SchemaProvider.Scalar(...)`, `SchemaProvider.Array(...)` and `SchemaProvider.Flatten(...)` compose
such a function from the built-in per-value decoders.

### Search filter, declared properties and built-in names

`LdapFilter` is required. Without one a search would read every object below `BaseDN`, so a run
with no filter fails before it searches.

`Properties` declares values added to each object: another name for an attribute, a composed
text, a constant, or a setting of the connector. The settings are available as
`<%Source:ServerName%>`, `<%Source:BaseDN%>` and so on, and the domain controller the run
selected as `<%Source:DomainController%>`. Placeholders and the target mapping are described in
[configuration-mapping.md](configuration-mapping.md).

The attributes loaded for an object are those the target asks for and those `Properties` is made
from. `PropertiesToLoad` replaces that list.

### Values of an attribute as a level of their own

A child that names an attribute under `Property` returns one entity per value of that attribute
instead of one per object: the value under the name of the attribute, with what the object
declared.

```yaml
Source:
  LdapFilter: "(&(objectCategory=group)(objectClass=group))"
  Properties: { group: "<%distinguishedName%>" }
  Children:
    - Property: member

Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  TableName: ADMember
  PrimaryKeys:
    groupDistinguishedName: "<%group%>"
    memberDistinguishedName: "<%member%>"
    ADMemberDomainFQDN: "<%Source:ServerName%>"
```

The configuration is the same for a full and a delta run. A full pass reads the attribute
through range retrieval, however many values a server returns per request. With `Delta: true` it
reads `msDS-ReplValueMetaData` instead, which keeps one entry per value ever written: a value
changed since the watermark is returned `Created` when its version is odd and `Deleted` when it
is even.

## Consumer

```yaml
Target:
  Type: "PenguinConverters.Syntra.Consumer.ActiveDirectory"
  ServerName: "dc01.corp.example.com"
  BaseDN: "OU=Managed,DC=corp,DC=example,DC=com"
  LdapFilter: "(objectClass=group)"
  DistinguishedName: "CN=<%displayName%>,OU=Managed,DC=corp,DC=example,DC=com"
  Create: true
  Update: true
  DeleteObjects: false
  Thresholds:
    DeletePercent: 10
  Properties:
    sAMAccountName: { Value: "<%mailNickname%>", PrimaryKey: true }
    objectClass:    { Value: "group", Immutable: true }
    description:    { Value: "<%description%>" }
```

Connection settings are those of the provider. `BaseDN` and `LdapFilter` are the boundary of
everything the consumer reads, writes or removes.

Only the attributes stated are written. `Properties` is the complete form; `PrimaryKeys` is the
short form for a key, `PrimaryKeys: { sAMAccountName: "<%mailNickname%>" }`. A value is nothing
(the source property named like the attribute), a placeholder, a composed text or a constant, as
described in [configuration-mapping.md](configuration-mapping.md).

### Matching and writing

Every single-valued `PrimaryKey` property becomes one term of the filter an entity is matched
with: `(&<LdapFilter>(sAMAccountName=…))`. Values are escaped. A property marked `Guid: true` is
searched and written in its 16-byte form.

| The filter matches | The consumer |
|---|---|
| no object | creates it under `DistinguishedName` when `Create` is on, with every property that renders a value |
| one object | replaces each attribute whose values differ, when `Update` is on |
| several objects | writes nothing for the entity and records the run as failed |

Primary keys and `Immutable` properties are written at creation only. A property the entity
holds no value for is left as the directory has it; a template with a placeholder the entity
cannot fill renders nothing. An entity in the `Deleted` state deletes its object only when
`DeleteObjects` is on.

### Memberships

A multi-valued primary key makes each entity one value of that attribute on the matched object:

```yaml
  Properties:
    sAMAccountName: { Value: "<%groupName%>", PrimaryKey: true }
    member:         { Value: "<%memberDistinguishedName%>", PrimaryKey: true, Array: true }
```

A delta adds the value as the entity arrives, or removes it when the entity is `Deleted`. A full
synchronization collects the values and reconciles when the source stream has ended: every object
in scope gains the values it lacks and loses the values the source did not deliver. An object in
scope that the source delivered nothing for loses all of them. Objects are never created from a
membership.

### Reconciliation safeguards

- Nothing is reconciled unless the source stream ended without an error and no write failed.
- Removals are refused as a whole when they exceed `Thresholds`: `DeletePercent` is the largest
  share of what is in scope (default 10), and `DeleteCount` an optional largest number. When
  both are set the stricter one decides. The run is then recorded as failed; additions have
  already been applied.
- With `DeleteObjects: true` a full synchronization deletes the objects in scope the source did
  not deliver, under the same threshold. It is off by default.

## Tests against a live directory

`Provider.ActiveDirectory.Tests` holds a fixture in the `Integration` category that reads the
domain the machine belongs to. It only reads, so any member of the domain can run it, and it is
ignored on a machine that reaches no domain controller.

```bash
dotnet test Provider.ActiveDirectory.Tests --filter "TestCategory=Integration"
```

| Variable | Replaces |
|---|---|
| `SYNTRA_TEST_AD_SERVER` | The domain of the machine |
| `SYNTRA_TEST_AD_BASEDN` | The naming context derived from the domain name |
| `SYNTRA_TEST_AD_PORT` | `389`; `636` selects LDAPS |
| `SYNTRA_TEST_AD_USERNAME`, `SYNTRA_TEST_AD_PASSWORD` | The account of the process |

The test of the Novell client runs only with a user name and password, since that client cannot
bind as the account of the process. On Windows it also compares its result with that of the
Microsoft client.

## Not covered

- `nTSecurityDescriptor` is surfaced as Base64. It is not decoded into access control entries.
- Site selection outside the domain controller locator of Windows does not follow site links to
  the next closest site: when no domain controller of the own site answers, any other is used.
- Renaming or moving an existing object is not done: `distinguishedName` is used at creation only.
