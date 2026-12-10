# PenguinConverters.Syntra.Provider.RESTful.ProviderBuilder class

Namespace: [PenguinConverters.Syntra.Provider.RESTful](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/ProviderBuilder.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L42)

Builds a [`Provider`](Provider.md) with its credentials, its transport and the Kiota middleware pipeline around them.

```csharp
public class ProviderBuilder : IProviderBuilder
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → ProviderBuilder  
Implements: [IProviderBuilder](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder")  
Derived: [PenguinConverters.Syntra.Provider.AzureResources.ProviderBuilder](../PenguinConverters.Syntra.Provider.AzureResources/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.CMDB.ProviderBuilder](../PenguinConverters.Syntra.Provider.CMDB/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Ciphersuite.ProviderBuilder](../PenguinConverters.Syntra.Provider.Ciphersuite/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Infoblox.ProviderBuilder](../PenguinConverters.Syntra.Provider.Infoblox/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Tenable.ProviderBuilder](../PenguinConverters.Syntra.Provider.Tenable/ProviderBuilder.md), [PenguinConverters.Syntra.Provider.Tufin.ProviderBuilder](../PenguinConverters.Syntra.Provider.Tufin/ProviderBuilder.md)  

## Remarks

A connector for a specific API derives from this builder and overrides [`ProviderBuilder.CreateProvider`](#createprovider) to return its own provider type. Everything else has a default that works, and each step is a `protected virtual` method:

- [`ProviderBuilder.CreateAuthenticationProvider`](#createauthenticationprovider-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret) - authenticate in a way the configured modes do not cover. Assigning [`ProviderBuilder.AuthenticationFactory`](#authenticationfactory) does the same without subclassing.
- [`ProviderBuilder.CreateTransport`](#createtransport-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret) - change how connections are made, for client certificates or a pinned certificate check.
- [`ProviderBuilder.CreateRequestOptions`](#createrequestoptions-penguinconverters-syntra-provider-restful-source-configuration) - change what the middleware pipeline does, such as which status codes are worth retrying.
- [`ProviderBuilder.ConfigureProvider`](#configureprovider-penguinconverters-syntra-provider-restful-provider) - register value handlers and the other retrieval hooks.

## Properties

| Name | Description |
|---|---|
| [AuthenticationFactory](#authenticationfactory) | Gets or sets a factory that builds the authentication provider, for a host wiring up a bespoke credential without deriving a builder. It takes precedence over the configured authentication mode. |
| [Logger](#logger) | Gets the logger diagnostics are written to. |

<a id="authenticationfactory"></a>

### AuthenticationFactory

Gets or sets a factory that builds the authentication provider, for a host wiring up a bespoke credential without deriving a builder. It takes precedence over the configured authentication mode.

```csharp
public Func<Configuration, DiscloseSecret, IAuthenticationProvider?>? AuthenticationFactory { get; set; }
```

**Type:** [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration"), [DiscloseSecret](../PenguinConverters.Syntra.Provider.RESTful.Authentication/DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret"), IAuthenticationProvider?&gt;?

Source: [Provider.RESTful/ProviderBuilder.cs line 75](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L75)

<a id="logger"></a>

### Logger

Gets the logger diagnostics are written to.

```csharp
protected ILogger Logger { get; }
```

**Type:** [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger")

Source: [Provider.RESTful/ProviderBuilder.cs line 80](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L80)

## Methods

| Name | Description |
|---|---|
| [AddConfiguration(byte\[\])](#addconfiguration-system-byte) | Adds the serialized configuration for the provider. |
| [AddDecryptor(Decryptor)](#adddecryptor-penguinconverters-keyra-decryptor) | Adds the Keyra decryptor used to disclose protected configuration values. |
| [AddDeserializer(Func&lt;byte\[\], Type, object&gt;)](#adddeserializer-system-func-system-byte-system-type-system-object) | Adds a deserializer function for converting byte arrays to typed configuration objects. |
| [AddLogger(ILogger)](#addlogger-microsoft-extensions-logging-ilogger) | Adds a logger instance for diagnostic output. |
| [AddMetadata(byte\[\])](#addmetadata-system-byte) | Adds the serialized metadata for delta synchronization. |
| [Build()](#build) | Builds and returns the configured [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance. |
| [ConfigureProvider(Provider)](#configureprovider-penguinconverters-syntra-provider-restful-provider) | Registers the retrieval hooks on a newly configured provider, before its HTTP client is built. A derived builder overrides this to attach value handlers, an entry transform or a content reader. |
| [CreateAuthenticationProvider(Configuration, DiscloseSecret)](#createauthenticationprovider-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret) | Builds the authentication provider requests are authenticated with. |
| [CreateProvider()](#createprovider) | Creates the provider instance this builder configures. A derived builder overrides this to return its own provider type. |
| [CreateRequestOptions(Configuration)](#createrequestoptions-penguinconverters-syntra-provider-restful-source-configuration) | Builds the options the Kiota middleware pipeline is assembled from. |
| [CreateTransport(Configuration, DiscloseSecret)](#createtransport-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret) | Builds the transport connections are made over. |

<a id="addconfiguration-system-byte"></a>

### AddConfiguration(byte\[\])

Adds the serialized configuration for the provider.

```csharp
public void AddConfiguration(byte[] configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[] | The serialized configuration bytes (JSON or YAML). |

Implements: [`IProviderBuilder.AddConfiguration`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addconfiguration-system-byte)

Source: [Provider.RESTful/ProviderBuilder.cs line 87](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L87)

<a id="adddecryptor-penguinconverters-keyra-decryptor"></a>

### AddDecryptor(Decryptor)

Adds the Keyra decryptor used to disclose protected configuration values.

```csharp
public void AddDecryptor(Decryptor decryptor)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `decryptor` | [Decryptor](../PenguinConverters.Keyra/Decryptor.md "PenguinConverters.Keyra.Decryptor") | The decryptor holding the vault key. It is owned by the caller and outlives the provider, so the provider must not dispose it. |

Implements: [`IProviderBuilder.AddDecryptor`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#adddecryptor-penguinconverters-keyra-decryptor)

Source: [Provider.RESTful/ProviderBuilder.cs line 111](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L111)

<a id="adddeserializer-system-func-system-byte-system-type-system-object"></a>

### AddDeserializer(Func&lt;byte\[\], Type, object&gt;)

Adds a deserializer function for converting byte arrays to typed configuration objects.

```csharp
public void AddDeserializer(Func<byte[], Type, object> deserializer)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `deserializer` | [Func](https://learn.microsoft.com/dotnet/api/system.func-3 "System.Func<T1, T2, TResult>")&lt;[byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[], [Type](https://learn.microsoft.com/dotnet/api/system.type "System.Type"), [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object")&gt; | A function that deserializes a byte array to an object of the specified type. |

Implements: [`IProviderBuilder.AddDeserializer`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#adddeserializer-system-func-system-byte-system-type-system-object)

Source: [Provider.RESTful/ProviderBuilder.cs line 99](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L99)

<a id="addlogger-microsoft-extensions-logging-ilogger"></a>

### AddLogger(ILogger)

Adds a logger instance for diagnostic output.

```csharp
public void AddLogger(ILogger logger)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `logger` | [ILogger](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.ilogger "Microsoft.Extensions.Logging.ILogger") | The logger to use. |

Implements: [`IProviderBuilder.AddLogger`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addlogger-microsoft-extensions-logging-ilogger)

Source: [Provider.RESTful/ProviderBuilder.cs line 105](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L105)

<a id="addmetadata-system-byte"></a>

### AddMetadata(byte\[\])

Adds the serialized metadata for delta synchronization.

```csharp
public void AddMetadata(byte[]? metadata)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `metadata` | [byte](https://learn.microsoft.com/dotnet/api/system.byte "System.Byte")[]? | The metadata bytes from the previous sync, or `null` for full sync. |

Implements: [`IProviderBuilder.AddMetadata`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#addmetadata-system-byte)

Source: [Provider.RESTful/ProviderBuilder.cs line 93](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L93)

<a id="build"></a>

### Build()

Builds and returns the configured [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance.

```csharp
public IProvider Build()
```

**Returns:** [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") - A fully configured provider ready for use.

Implements: [`IProviderBuilder.Build`](../PenguinConverters.Syntra.Core.Source/IProviderBuilder.md#build)

Source: [Provider.RESTful/ProviderBuilder.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L117)

<a id="configureprovider-penguinconverters-syntra-provider-restful-provider"></a>

### ConfigureProvider(Provider)

Registers the retrieval hooks on a newly configured provider, before its HTTP client is built. A derived builder overrides this to attach value handlers, an entry transform or a content reader.

```csharp
protected virtual void ConfigureProvider(Provider provider)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `provider` | [Provider](Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") | The provider being built. |

Source: [Provider.RESTful/ProviderBuilder.cs line 172](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L172)

<a id="createauthenticationprovider-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret"></a>

### CreateAuthenticationProvider(Configuration, DiscloseSecret)

Builds the authentication provider requests are authenticated with.

```csharp
protected virtual IAuthenticationProvider? CreateAuthenticationProvider(Configuration configuration, DiscloseSecret disclose)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The root configuration carrying the credentials. |
| `disclose` | [DiscloseSecret](../PenguinConverters.Syntra.Provider.RESTful.Authentication/DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | The delegate that discloses a configured secret. |

**Returns:** IAuthenticationProvider? - The authentication provider, or `null` when the API is anonymous.

Source: [Provider.RESTful/ProviderBuilder.cs line 184](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L184)

<a id="createprovider"></a>

### CreateProvider()

Creates the provider instance this builder configures. A derived builder overrides this to return its own provider type.

```csharp
protected virtual Provider CreateProvider()
```

**Returns:** [Provider](Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") - The provider.

Source: [Provider.RESTful/ProviderBuilder.cs line 161](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L161)

<a id="createrequestoptions-penguinconverters-syntra-provider-restful-source-configuration"></a>

### CreateRequestOptions(Configuration)

Builds the options the Kiota middleware pipeline is assembled from.

```csharp
protected virtual IRequestOption[] CreateRequestOptions(Configuration configuration)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The root configuration. |

**Returns:** IRequestOption[] - The options.

Source: [Provider.RESTful/ProviderBuilder.cs line 257](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L257)

<a id="createtransport-penguinconverters-syntra-provider-restful-source-configuration-penguinconverters-syntra-provider-restful-authentication-disclosesecret"></a>

### CreateTransport(Configuration, DiscloseSecret)

Builds the transport connections are made over.

```csharp
protected virtual HttpMessageHandler CreateTransport(Configuration configuration, DiscloseSecret disclose)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `configuration` | [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") | The root configuration. |
| `disclose` | [DiscloseSecret](../PenguinConverters.Syntra.Provider.RESTful.Authentication/DiscloseSecret.md "PenguinConverters.Syntra.Provider.RESTful.Authentication.DiscloseSecret") | The delegate that discloses a configured secret. |

**Returns:** [HttpMessageHandler](https://learn.microsoft.com/dotnet/api/system.net.http.httpmessagehandler "System.Net.Http.HttpMessageHandler") - The transport.

**Remarks**

A pooled connection is retired on a lifetime rather than kept indefinitely, so that a changed DNS answer - a failed-over appliance, a rotated load balancer - is picked up without restarting the host.

Source: [Provider.RESTful/ProviderBuilder.cs line 214](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/ProviderBuilder.cs#L214)
