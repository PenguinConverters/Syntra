# PenguinConverters.Syntra.Provider.ActiveDirectory.Source.Child class

Namespace: [PenguinConverters.Syntra.Provider.ActiveDirectory.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.ActiveDirectory](../assemblies/PenguinConverters.Syntra.Provider.ActiveDirectory.md)  
Source: [Provider.ActiveDirectory/Source/Configuration.cs line 218](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Source/Configuration.cs#L218)

A level below the objects of the search: the values of one multi-valued attribute of each object, such as the members of a group, or the rights of the security descriptor an attribute of security descriptor syntax holds, such as `nTSecurityDescriptor`.

```csharp
public class Child
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Child  

## Remarks

A full pass reads the values the attribute holds. A delta pass reads the replication metadata of the attribute instead, which also reports the values removed since the previous run. A security descriptor is read with the object in the search itself, on a full and a delta pass alike; it keeps no replication metadata per right, so a right removed since the previous run is reconciled by a full pass only.

## Properties

| Name | Description |
|---|---|
| [Inherited](#inherited) | Gets or sets a value indicating whether the rights a security descriptor inherited from the objects above are returned as well. `false` returns the rights set on the object itself, where a delegation is made. Ignored for an attribute that does not hold a security descriptor. Defaults to `false`. |
| [Properties](#properties) | Gets or sets what each value declares in addition to what the object above it declared. A placeholder names the attribute of this level, a value declared above, or a setting of the connector. |
| [Property](#property) | Gets or sets the attribute whose values are the objects of this level. Each value is held under the name of the attribute. For an attribute of security descriptor syntax each right is one object of the level, described by the properties the provider names (`trusteeSid`, `accessControlType`, `accessRight` and the others), and the attribute name is held under `securityAttribute`. |

<a id="inherited"></a>

### Inherited

Gets or sets a value indicating whether the rights a security descriptor inherited from the objects above are returned as well. `false` returns the rights set on the object itself, where a delegation is made. Ignored for an attribute that does not hold a security descriptor. Defaults to `false`.

```csharp
public bool Inherited { get; set; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

**Example**

true

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 239](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Source/Configuration.cs#L239)

<a id="properties"></a>

### Properties

Gets or sets what each value declares in addition to what the object above it declared. A placeholder names the attribute of this level, a value declared above, or a setting of the connector.

```csharp
public SortedList<string, object>? Properties { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt;?

**Example**

{ memberDistinguishedName: "&lt;%member%&gt;" }

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 247](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Source/Configuration.cs#L247)

<a id="property"></a>

### Property

Gets or sets the attribute whose values are the objects of this level. Each value is held under the name of the attribute. For an attribute of security descriptor syntax each right is one object of the level, described by the properties the provider names (`trusteeSid`, `accessControlType`, `accessRight` and the others), and the attribute name is held under `securityAttribute`.

```csharp
public string? Property { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

member

Source: [Provider.ActiveDirectory/Source/Configuration.cs line 230](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.ActiveDirectory/Source/Configuration.cs#L230)
