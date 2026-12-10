# PenguinConverters.Syntra.Api.ApiException class

Namespace: [PenguinConverters.Syntra.Api](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/ApiException.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L6)

A failure of a request that is reported to the caller with a status and a code.

```csharp
public sealed class ApiException : Exception
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") → ApiException  
Implements: [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

## Constructors

| Name | Description |
|---|---|
| [ApiException(int, string, string)](#ctor-system-int32-system-string-system-string) | Initializes a new instance of the [`ApiException`](ApiException.md) class. |

<a id="ctor-system-int32-system-string-system-string"></a>

### ApiException(int, string, string)

Initializes a new instance of the [`ApiException`](ApiException.md) class.

```csharp
public ApiException(int statusCode, string code, string message)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `statusCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | HTTP status the request is answered with. |
| `code` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Code that names the failure. |
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Message for the caller. |

Source: [Api/ApiException.cs line 16](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L16)

## Properties

| Name | Description |
|---|---|
| [Allow](#allow) | Gets or sets the methods the addressed object answers to, sent in the `Allow` header. |
| [Code](#code) | Gets the code that names the failure. |
| [RetryAfterSeconds](#retryafterseconds) | Gets or sets the number of seconds after which the caller may try again, sent in the `Retry-After` header. |
| [StatusCode](#statuscode) | Gets the HTTP status the request is answered with. |
| [WwwAuthenticate](#wwwauthenticate) | Gets or sets the challenge sent in the `WWW-Authenticate` header, which tells a caller answered with status 401 how to authenticate. |

<a id="allow"></a>

### Allow

Gets or sets the methods the addressed object answers to, sent in the `Allow` header.

```csharp
public string? Allow { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/ApiException.cs line 40](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L40)

<a id="code"></a>

### Code

Gets the code that names the failure.

```csharp
public string Code { get; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Api/ApiException.cs line 35](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L35)

<a id="retryafterseconds"></a>

### RetryAfterSeconds

Gets or sets the number of seconds after which the caller may try again, sent in the `Retry-After` header.

```csharp
public int? RetryAfterSeconds { get; init; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")?

Source: [Api/ApiException.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L46)

<a id="statuscode"></a>

### StatusCode

Gets the HTTP status the request is answered with.

```csharp
public int StatusCode { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Api/ApiException.cs line 30](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L30)

<a id="wwwauthenticate"></a>

### WwwAuthenticate

Gets or sets the challenge sent in the `WWW-Authenticate` header, which tells a caller answered with status 401 how to authenticate.

```csharp
public string? WwwAuthenticate { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

Source: [Api/ApiException.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L52)

## Methods

| Name | Description |
|---|---|
| [BadRequest(string)](#badrequest-system-string) | Creates the failure of a request that is malformed. |
| [MethodNotAllowed(string, string)](#methodnotallowed-system-string-system-string) | Creates the failure of a request made with a method the addressed object does not answer to. |
| [NotAcceptable(string)](#notacceptable-system-string) | Creates the failure of a request whose `Accept` header names no format the addressed resource is served in. |
| [NotFound(string)](#notfound-system-string) | Creates the failure of a request for an object that does not exist or that the caller may not reach. The two are not told apart, so the answer does not reveal which objects exist. |

<a id="badrequest-system-string"></a>

### BadRequest(string)

Creates the failure of a request that is malformed.

```csharp
public static ApiException BadRequest(string message)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Message for the caller. |

**Returns:** [ApiException](ApiException.md "PenguinConverters.Syntra.Api.ApiException") - A failure answered with status 400.

Source: [Api/ApiException.cs line 63](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L63)

<a id="methodnotallowed-system-string-system-string"></a>

### MethodNotAllowed(string, string)

Creates the failure of a request made with a method the addressed object does not answer to.

```csharp
public static ApiException MethodNotAllowed(string name, string allow)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |
| `allow` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The method the object answers to. |

**Returns:** [ApiException](ApiException.md "PenguinConverters.Syntra.Api.ApiException") - A failure answered with status 405.

Source: [Api/ApiException.cs line 90](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L90)

<a id="notacceptable-system-string"></a>

### NotAcceptable(string)

Creates the failure of a request whose `Accept` header names no format the addressed resource is served in.

```csharp
public static ApiException NotAcceptable(string message)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Message for the caller, naming the formats that are served. |

**Returns:** [ApiException](ApiException.md "PenguinConverters.Syntra.Api.ApiException") - A failure answered with status 406.

Source: [Api/ApiException.cs line 107](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L107)

<a id="notfound-system-string"></a>

### NotFound(string)

Creates the failure of a request for an object that does not exist or that the caller may not reach. The two are not told apart, so the answer does not reveal which objects exist.

```csharp
public static ApiException NotFound(string name)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `name` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | Name the request addressed. |

**Returns:** [ApiException](ApiException.md "PenguinConverters.Syntra.Api.ApiException") - A failure answered with status 404.

Source: [Api/ApiException.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/ApiException.cs#L75)
