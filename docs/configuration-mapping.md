# Syntra - Placeholders, Levels and Mapping

Every connector reads its configuration the same way. This page is the one description of it;
the connector pages only add what is specific to a connector.

## Placeholders

A placeholder is a name between `<%` and `%>`.

| Written | Stands for |
|---|---|
| `<%name%>` | a property of the current object, or a value a level above declared |
| `<%properties.tenantId%>` | a value inside a nested object of the current object |
| `<%Source:Name%>` | a setting of the source connector, by its own name: `<%Source:TenantId%>`, `<%Source:ServerName%>` |
| `<%Job:ObjectNamespace%>` | the name of the synchronization |

A name is resolved against the object itself first, then against what was declared above it.
`Source:` and `Job:` names are never data of an object, so they cannot collide with a property.

A setting holding a secret cannot be referred to, and a `Source:` name that is no setting of the
connector is a configuration error reported when the run starts. A connector may add facts it
only knows while it runs under the same form; the Active Directory provider offers
`<%Source:DomainController%>`, the domain controller it selected.

## Levels in a source

A source reads one level of objects, or several levels nested below each other: groups and their
members, subscriptions and their resource groups and their resources.

| Setting | Meaning |
|---|---|
| `Properties` | What a level declares. The values are added to its own objects and handed to every level below. A level below sees nothing of the level above except this. |
| `Children` | The levels read for each object of this level. Only the deepest level is streamed, so one configuration fills one target. |
| `EndPoint` on a child | The level is requested once per object above it. Its placeholders name what was declared above. |
| `Property` on a child | The level is read from that property of the object above it, which was already returned. No request is made. A value that is an object brings its own properties; any other value is held under the name of the property. |
| `PropertiesToLoad` | Replaces what a level would load by itself. |

A value under `Properties` is a single placeholder, a text with placeholders in it, or a constant:

```yaml
Properties:
  objectId: "<%id%>"                              # another name for a property
  label: "<%displayName%> (<%Source:TenantId%>)"  # composed
  objectClass: "Group"                            # constant
```

A placeholder in the address of a child that names nothing a level above declared is a
configuration error reported when the run starts.

### What a level loads

What is referred to is what is loaded:

- the level that is streamed loads what the target asks for;
- a level above it loads what its `Properties` are made from and what its children read through
  `Property`.

`PropertiesToLoad` is needed only where a level has to load something nothing refers to.

### Full and delta

Whether a relationship is requested or read from a property is stated, because the two differ in
what a delta reports. Microsoft Graph is the example: a full pass may request
`groups/<%objectId%>/members` per group, while a delta response already carries the changes of a
group in its `members@delta` property, removed members included.

```yaml
# full                                          # delta
EndPoint: groups                                EndPoint: groups
Properties: { objectId: "<%id%>" }              Properties: { objectId: "<%id%>" }
Children:                                       Children:
  - EndPoint: "groups/<%objectId%>/members"       - Property: "members@delta"
```

## Mapping in a target

A target states only what the source does not already answer by name.

`Consumer.AzureSQL` takes its column list from the table: every writable column is filled from
the source property named like it. Two settings state the exceptions.

| Setting | For |
|---|---|
| `PrimaryKeys` | the key columns, each with its value; the short form |
| `Properties` | a column whose value is not the property of the same name; the complete form, `{ Value, PrimaryKey }` |
| `ColumnsToIgnore` | a column that must not be written although the source returns a property of its name |

A value is written the same way in both:

| Written | Means |
|---|---|
| nothing | the source property named like the column |
| `"<%x%>"` | another property, a declared value, or a setting |
| `"<%displayName%>-managed"` | composed text |
| `"Group"` | a constant |

```yaml
Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  TableName: AZMember
  PrimaryKeys:
    id:
    objectId:
    tenantId: "<%Source:TenantId%>"
    ODataType: "<%@odata.type%>"
    ObjectClass: "Group"
```

- A constant written for a key column marks the rows the synchronization owns. Reconciliation
  considers only rows carrying it, so several synchronizations can share one table.
  `DeletionConstraints` adds further conditions.
- A column named after the table - `AZMemberInserted`, `AZMemberId` - is maintained by the
  database and is left alone unless it is stated.
- A column that was to be filled by name and never received a value is logged once per run. A
  column the source has nothing for is written as `NULL`; list it under `ColumnsToIgnore` when it
  is maintained elsewhere.

`Consumer.ActiveDirectory` writes only the attributes stated under `Properties` or `PrimaryKeys`,
with the same values. Nothing is filled by name there.

The target asks the source for exactly what its values refer to, built-in names included, so a
setting such as the tenant reaches a row only when a value asks for it.
