# PenguinConverters.Keyra.KeyFileException class

Namespace: [PenguinConverters.Keyra](README.md)  
Assembly: [PenguinConverters.Keyra](../assemblies/PenguinConverters.Keyra.md)

A key file [`KeyFileBuilder.Write`](KeyFileBuilder.md#write-system-string-system-boolean) refused, with the reason as a value so a head can show its own message for it.

```csharp
public sealed class KeyFileException : InvalidOperationException
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") → [SystemException](https://learn.microsoft.com/dotnet/api/system.systemexception "System.SystemException") → [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") → KeyFileException  
Implements: [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

## Constructors

| Name | Description |
|---|---|
| [KeyFileException(KeyFileRefusal, string, Exception)](#ctor-penguinconverters-keyra-keyfilerefusal-system-string-system-exception) | Creates the refusal. |

<a id="ctor-penguinconverters-keyra-keyfilerefusal-system-string-system-exception"></a>

### KeyFileException(KeyFileRefusal, string, Exception)

Creates the refusal.

```csharp
public KeyFileException(KeyFileRefusal refusal, string message, Exception? innerException = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `refusal` | [KeyFileRefusal](KeyFileRefusal.md "PenguinConverters.Keyra.KeyFileRefusal") | Why the key file was refused. |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The SDK's description. |
| `innerException` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception")? | The cause, or null. |

## Properties

| Name | Description |
|---|---|
| [MemberWarning](#memberwarning) | For [`KeyFileRefusal.MemberFailed`](KeyFileRefusal.md#memberfailed): the last warning the member reported, or null. |
| [Refusal](#refusal) | Why the key file was refused. |

<a id="memberwarning"></a>

### MemberWarning

For [`KeyFileRefusal.MemberFailed`](KeyFileRefusal.md#memberfailed): the last warning the member reported, or null.

```csharp
public string? MemberWarning { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

<a id="refusal"></a>

### Refusal

Why the key file was refused.

```csharp
public KeyFileRefusal Refusal { get; }
```

**Type:** [KeyFileRefusal](KeyFileRefusal.md "PenguinConverters.Keyra.KeyFileRefusal")
