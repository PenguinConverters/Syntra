# PenguinConverters.Keyra.VaultChainBuilder class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

Builds a [`VaultChain`](VaultChain.md).

```csharp
public class VaultChainBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → VaultChainBuilder  

## Example

```csharp
VaultChain chain = new VaultChainBuilder()
    .AddWindowsPrincipal("S-1-5-21-1004336348-1177238915-682003330-1110")  // opens for this group
    .AddPassword(password)   // and asks for a password too
    .Build();
```

## Constructors

| Name | Description |
|---|---|
| [VaultChainBuilder()](#ctor) |   |

<a id="ctor"></a>

### VaultChainBuilder()

```csharp
public VaultChainBuilder()
```

## Methods

| Name | Description |
|---|---|
| [AddPassword(SecureString)](#addpassword-system-security-securestring) | Adds a password member. Each call adds one; the vault then asks for them in this order. |
| [AddWindowsPrincipal(string)](#addwindowsprincipal-system-string) | Binds the Windows member to a principal instead of Core's default, and adds the member when [`VaultChainBuilder.UseWindowsAccount`](#usewindowsaccount) was not called: a Security Identifier (SID) of a user or group, such as `S-1-5-21-...-1110`, `LOCAL=user` or `LOCAL=machine`. A principal given twice counts once. Under the data leakage prevention policy every one must be a user or group of the user's domain. |
| [AllowWeakChain()](#allowweakchain) | Accepts a chain with no member contributing key material, whose key derives from key.json alone, or a threshold with a combination that holds no secret. Pass it only from the user's explicit choice. |
| [Build()](#build) | Builds the chain. |
| [RequireAllPrincipals(bool)](#requireallprincipals-system-boolean) | Whether every Windows principal must authorise (the default) or any one of them. Under "all", the account opening the vault must match every principal: a user and a group the user is in is the usual pair; two different users give a vault neither can open. |
| [UseWindowsAccount()](#usewindowsaccount) | Adds the Windows (DPAPI-NG) member. Without [`VaultChainBuilder.AddWindowsPrincipal`](#addwindowsprincipal-system-string) it is bound to Core's default (`WindowsPrincipalRule.Default`): the current account when it is a vault's only member or off-domain, otherwise Domain Users; a share or export always defaults to Domain Users. |
| [WithThreshold(ChainThreshold)](#withthreshold-penguinconverters-keyra-core-authentication-chainthreshold) | Opens the vault with some of its members. Positions count the Windows member first when there is one, then the passwords in the order added. A Windows member is at hand only for the accounts it is bound to. A password given here is not typed twice, so its source must be correct: a typo makes a combination nobody can type. |

<a id="addpassword-system-security-securestring"></a>

### AddPassword(SecureString)

Adds a password member. Each call adds one; the vault then asks for them in this order.

```csharp
public VaultChainBuilder AddPassword(SecureString password)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `password` | [SecureString](https://learn.microsoft.com/dotnet/api/system.security.securestring "System.Security.SecureString") | The password; kept by reference, so the caller disposes it after use. |

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")

<a id="addwindowsprincipal-system-string"></a>

### AddWindowsPrincipal(string)

Binds the Windows member to a principal instead of Core's default, and adds the member when [`VaultChainBuilder.UseWindowsAccount`](#usewindowsaccount) was not called: a Security Identifier (SID) of a user or group, such as `S-1-5-21-...-1110`, `LOCAL=user` or `LOCAL=machine`. A principal given twice counts once. Under the data leakage prevention policy every one must be a user or group of the user's domain.

```csharp
public VaultChainBuilder AddWindowsPrincipal(string principal)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `principal` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The SID (with or without `SID=`) or local scope. |

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")

**Exceptions**

| Exception | Condition |
|---|---|
| [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception "System.ArgumentException") | Neither a SID nor a local scope. |

<a id="allowweakchain"></a>

### AllowWeakChain()

Accepts a chain with no member contributing key material, whose key derives from key.json alone, or a threshold with a combination that holds no secret. Pass it only from the user's explicit choice.

```csharp
public VaultChainBuilder AllowWeakChain()
```

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")

<a id="build"></a>

### Build()

Builds the chain.

```csharp
public VaultChain Build()
```

**Returns:** [VaultChain](VaultChain.md "PenguinConverters.Keyra.VaultChain")

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The chain has no member and [`VaultChainBuilder.AllowWeakChain`](#allowweakchain) was not called. |

<a id="requireallprincipals-system-boolean"></a>

### RequireAllPrincipals(bool)

Whether every Windows principal must authorise (the default) or any one of them. Under "all", the account opening the vault must match every principal: a user and a group the user is in is the usual pair; two different users give a vault neither can open.

```csharp
public VaultChainBuilder RequireAllPrincipals(bool requireAll = true)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `requireAll` | [bool](https://learn.microsoft.com/dotnet/api/system.boolean "System.Boolean") | True for AND, false for OR. |

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")

<a id="usewindowsaccount"></a>

### UseWindowsAccount()

Adds the Windows (DPAPI-NG) member. Without [`VaultChainBuilder.AddWindowsPrincipal`](#addwindowsprincipal-system-string) it is bound to Core's default (`WindowsPrincipalRule.Default`): the current account when it is a vault's only member or off-domain, otherwise Domain Users; a share or export always defaults to Domain Users.

```csharp
public VaultChainBuilder UseWindowsAccount()
```

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")

<a id="withthreshold-penguinconverters-keyra-core-authentication-chainthreshold"></a>

### WithThreshold(ChainThreshold)

Opens the vault with some of its members. Positions count the Windows member first when there is one, then the passwords in the order added. A Windows member is at hand only for the accounts it is bound to. A password given here is not typed twice, so its source must be correct: a typo makes a combination nobody can type.

```csharp
public VaultChainBuilder WithThreshold(ChainThreshold? threshold)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `threshold` | ChainThreshold? | The threshold, or null when every member is needed. |

**Returns:** [VaultChainBuilder](VaultChainBuilder.md "PenguinConverters.Keyra.VaultChainBuilder")
