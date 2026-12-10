# PenguinConverters.Syntra.ActiveDirectory.WellKnownObjectTypes class

Namespace: [PenguinConverters.Syntra.ActiveDirectory](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/WellKnownObjectTypes.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/WellKnownObjectTypes.cs#L20)

Names the GUIDs an access control entry limits its rights by when the directory itself does not: the `schemaIDGUID` of the classes and attributes of the base schema an access control list commonly names, by LDAP display name, and the `rightsGuid` of every extended right, property set and validated write Windows Server defines, by common name.

```csharp
public static class WellKnownObjectTypes
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → WellKnownObjectTypes  

## Remarks

These GUIDs are fixed by Microsoft and the same in every forest; the names are those the directory returns, so a name taken from here equals the one read from the schema. Where a validated write shares its GUID with the attribute it writes, the attribute name is given, as the schema is read first. The names read from the directory take precedence; schema extensions whose GUIDs differ per forest, such as the attributes of legacy LAPS, are named only by the directory.

## Properties

| Name | Description |
|---|---|
| [Names](#names) | Gets the names of the well-known GUIDs, keyed by GUID. |

<a id="names"></a>

### Names

Gets the names of the well-known GUIDs, keyed by GUID.

```csharp
public static IReadOnlyDictionary<Guid, string> Names { get; }
```

**Type:** [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2 "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>")&lt;[Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;

Source: [ActiveDirectory/WellKnownObjectTypes.cs line 182](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/WellKnownObjectTypes.cs#L182)

## Methods

| Name | Description |
|---|---|
| [TryGetName(Guid, out string)](#trygetname-system-guid-system-string) | Gets the name of a well-known class, attribute, extended right, property set or validated write. |

<a id="trygetname-system-guid-system-string"></a>

### TryGetName(Guid, out string)

Gets the name of a well-known class, attribute, extended right, property set or validated write.

```csharp
public static bool TryGetName(Guid objectType, out string? name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `objectType` | [Guid](https://learn.microsoft.com/dotnet/api/system.guid "System.Guid") | The GUID an access control entry names. |
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")? | The name, when the GUID is well known; otherwise `null`. |

**Returns:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") - `true` when the GUID is well known.

Source: [ActiveDirectory/WellKnownObjectTypes.cs line 195](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/WellKnownObjectTypes.cs#L195)
