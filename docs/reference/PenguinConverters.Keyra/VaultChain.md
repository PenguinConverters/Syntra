# PenguinConverters.Keyra.VaultChain class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Who can open a vault: the authenticator chain a new vault is created with, or an open vault is moved to. Built with [`VaultChainBuilder`](VaultChainBuilder.md). Holds the caller's passwords without copying them; the caller keeps and disposes them, and the chain is composed only when it is used.

```csharp
public sealed class VaultChain
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultChain  

## Properties

| Name | Description |
|---|---|
| [AllowWeakChain](#allowweakchain) | The caller chose a chain with no member contributing key material, whose key derives from key.json alone. Without it such a chain is refused. |
| [PasswordCount](#passwordcount) | How many password members the chain has. |
| [RequireAllPrincipals](#requireallprincipals) | Whether every Windows principal must authorise (AND) or any one (OR). |
| [Threshold](#threshold) | How many members are enough to open the vault; null when every member is needed. |
| [WindowsAccount](#windowsaccount) | Whether the chain has the Windows (DPAPI-NG) member. |
| [WindowsPrincipals](#windowsprincipals) | The principals the Windows member is bound to, as given; empty for Core's default (`WindowsPrincipalRule.Default`). |

<a id="allowweakchain"></a>

### AllowWeakChain

The caller chose a chain with no member contributing key material, whose key derives from key.json alone. Without it such a chain is refused.

```csharp
public bool AllowWeakChain { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="passwordcount"></a>

### PasswordCount

How many password members the chain has.

```csharp
public int PasswordCount { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

<a id="requireallprincipals"></a>

### RequireAllPrincipals

Whether every Windows principal must authorise (AND) or any one (OR).

```csharp
public bool RequireAllPrincipals { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="threshold"></a>

### Threshold

How many members are enough to open the vault; null when every member is needed.

```csharp
public ChainThreshold? Threshold { get; }
```

**Type:** ChainThreshold?

<a id="windowsaccount"></a>

### WindowsAccount

Whether the chain has the Windows (DPAPI-NG) member.

```csharp
public bool WindowsAccount { get; }
```

**Type:** [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean")

<a id="windowsprincipals"></a>

### WindowsPrincipals

The principals the Windows member is bound to, as given; empty for Core's default (`WindowsPrincipalRule.Default`).

```csharp
public IReadOnlyList<string> WindowsPrincipals { get; }
```

**Type:** [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1 "System.Collections.Generic.IReadOnlyList<T>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;
