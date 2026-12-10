# PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationSettings class

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 13](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L13)

Credentials and the protocol they are presented with.

```csharp
public class AuthenticationSettings
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → AuthenticationSettings  

## Remarks

Every credential is a Keyra [`Secret`](../PenguinConverters.Keyra.Settings/Secret.md), so a configuration file may carry it either as plaintext or as ciphertext the pipeline's decryptor discloses. Which of the properties are consulted depends on [`AuthenticationSettings.Mode`](#mode).

## Fields

| Name | Description |
|---|---|
| [DefaultHeaderName](#defaultheadername) | Header a credential is attached to when none is configured. |
| [DefaultScheme](#defaultscheme) | Scheme a token is presented under when none is configured. |
| [DefaultTokenExpiryMarginSeconds](#defaulttokenexpirymarginseconds) | Seconds a cached token is retired ahead of its stated expiry, so that a token is never presented to the API in the moment it lapses. |
| [DefaultTokenLifetimeSeconds](#defaulttokenlifetimeseconds) | Lifetime in seconds a token is cached for when the token response states none. |
| [DefaultValueFormat](#defaultvalueformat) | Format a credential value is composed with when none is configured, which presents it unchanged. |

<a id="defaultheadername"></a>

### DefaultHeaderName

Header a credential is attached to when none is configured.

```csharp
public const string DefaultHeaderName = "Authorization"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L20)

<a id="defaultscheme"></a>

### DefaultScheme

Scheme a token is presented under when none is configured.

```csharp
public const string DefaultScheme = "Bearer"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 25](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L25)

<a id="defaulttokenexpirymarginseconds"></a>

### DefaultTokenExpiryMarginSeconds

Seconds a cached token is retired ahead of its stated expiry, so that a token is never presented to the API in the moment it lapses.

```csharp
public const int DefaultTokenExpiryMarginSeconds = 60
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 42](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L42)

<a id="defaulttokenlifetimeseconds"></a>

### DefaultTokenLifetimeSeconds

Lifetime in seconds a token is cached for when the token response states none.

```csharp
public const int DefaultTokenLifetimeSeconds = 3000
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L36)

<a id="defaultvalueformat"></a>

### DefaultValueFormat

Format a credential value is composed with when none is configured, which presents it unchanged.

```csharp
public const string DefaultValueFormat = "{0}"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L31)

## Properties

| Name | Description |
|---|---|
| [ClientId](#clientid) | Gets or sets the client identifier for [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials). |
| [ClientSecret](#clientsecret) | Gets or sets the client secret for [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials). |
| [ExpiresInPath](#expiresinpath) | Gets or sets the path to the lifetime in seconds within the token response, such as `expires_in`. When it is absent, [`AuthenticationSettings.TokenLifetimeSeconds`](#tokenlifetimeseconds) applies. |
| [HeaderName](#headername) | Gets or sets the header the credential is attached to. Defaults to `Authorization`. |
| [Key](#key) | Gets or sets the fixed credential for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey) and [`AuthenticationMode.Token`](AuthenticationMode.md#token). It is substituted for `{0}` of [`AuthenticationSettings.ValueFormat`](#valueformat). |
| [LogoutEndPoint](#logoutendpoint) | Gets or sets the endpoint a session is released at when the provider is disposed, absolute or relative to the base URL. Leaving it unset abandons the session instead, which the API expires on its own schedule. |
| [Mode](#mode) | Gets or sets how requests are authenticated. Defaults to `None`. |
| [ParameterName](#parametername) | Gets or sets the query parameter the credential is attached to instead of a header. Consulted for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey) only; when it is set, [`AuthenticationSettings.HeaderName`](#headername) is not used. |
| [Password](#password) | Gets or sets the password for [`AuthenticationMode.Basic`](AuthenticationMode.md#basic) and [`AuthenticationMode.Session`](AuthenticationMode.md#session). |
| [PasswordField](#passwordfield) | Gets or sets the field name the password is sent under in a login request. Defaults to `password`. |
| [RequestFields](#requestfields) | Gets or sets further fields sent with the token or login request, such as an audience or a grant type an API spells differently. |
| [RequestFormat](#requestformat) | Gets or sets how the credentials of the token request are encoded. Defaults to `Form`. |
| [Scheme](#scheme) | Gets or sets the scheme a token is presented under, which prefixes the header value. Defaults to `Bearer`; an API that names its own scheme, such as `AR-JWT`, sets it here. An empty value presents the token with no prefix. |
| [Scope](#scope) | Gets or sets the scope requested by a client credentials grant. |
| [SecondaryKey](#secondarykey) | Gets or sets the second half of a composite fixed credential, substituted for `{1}` of [`AuthenticationSettings.ValueFormat`](#valueformat). An API that identifies a caller by an access key and a secret key in one header needs it. |
| [TokenEndPoint](#tokenendpoint) | Gets or sets the endpoint a token is requested from, absolute or relative to the base URL. Required by [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials) and [`AuthenticationMode.Session`](AuthenticationMode.md#session). |
| [TokenLifetimeSeconds](#tokenlifetimeseconds) | Gets or sets the lifetime in seconds a token is cached for when the response states none. Defaults to `3000`. |
| [TokenPath](#tokenpath) | Gets or sets the path to the token within the token response, such as `access_token`. Leaving it unset treats the whole response body as the token, which is how a login endpoint that answers with a bare string behaves. |
| [Username](#username) | Gets or sets the username for [`AuthenticationMode.Basic`](AuthenticationMode.md#basic) and [`AuthenticationMode.Session`](AuthenticationMode.md#session). |
| [UsernameField](#usernamefield) | Gets or sets the field name the username is sent under in a login request. Defaults to `username`. |
| [ValueFormat](#valueformat) | Gets or sets the composite format the credential value is built with, where `{0}` is [`AuthenticationSettings.Key`](#key) and `{1}` is [`AuthenticationSettings.SecondaryKey`](#secondarykey). Defaults to `{0}`. Consulted for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey). |

<a id="clientid"></a>

### ClientId

Gets or sets the client identifier for [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials).

```csharp
public Secret? ClientId { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "00000000-0000-0000-0000-000000000000", Protected: false }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 72](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L72)

<a id="clientsecret"></a>

### ClientSecret

Gets or sets the client secret for [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials).

```csharp
public Secret? ClientSecret { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 78](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L78)

<a id="expiresinpath"></a>

### ExpiresInPath

Gets or sets the path to the lifetime in seconds within the token response, such as `expires_in`. When it is absent, [`AuthenticationSettings.TokenLifetimeSeconds`](#tokenlifetimeseconds) applies.

```csharp
public string? ExpiresInPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

expires\_in

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 169](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L169)

<a id="headername"></a>

### HeaderName

Gets or sets the header the credential is attached to. Defaults to `Authorization`.

```csharp
public string HeaderName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

X-API-Key

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 101](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L101)

<a id="key"></a>

### Key

Gets or sets the fixed credential for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey) and [`AuthenticationMode.Token`](AuthenticationMode.md#token). It is substituted for `{0}` of [`AuthenticationSettings.ValueFormat`](#valueformat).

```csharp
public Secret? Key { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 86](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L86)

<a id="logoutendpoint"></a>

### LogoutEndPoint

Gets or sets the endpoint a session is released at when the provider is disposed, absolute or relative to the base URL. Leaving it unset abandons the session instead, which the API expires on its own schedule.

```csharp
public string? LogoutEndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

api/v1/logout

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L141)

<a id="mode"></a>

### Mode

Gets or sets how requests are authenticated. Defaults to `None`.

```csharp
public AuthenticationMode Mode { get; set; }
```

**Type:** [AuthenticationMode](AuthenticationMode.md "PenguinConverters.Syntra.Provider.RESTful.Source.AuthenticationMode")

**Example**

ClientCredentials

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 52](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L52)

<a id="parametername"></a>

### ParameterName

Gets or sets the query parameter the credential is attached to instead of a header. Consulted for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey) only; when it is set, [`AuthenticationSettings.HeaderName`](#headername) is not used.

```csharp
public string? ParameterName { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

api\_key

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 109](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L109)

<a id="password"></a>

### Password

Gets or sets the password for [`AuthenticationMode.Basic`](AuthenticationMode.md#basic) and [`AuthenticationMode.Session`](AuthenticationMode.md#session).

```csharp
public Secret? Password { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 66](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L66)

<a id="passwordfield"></a>

### PasswordField

Gets or sets the field name the password is sent under in a login request. Defaults to `password`.

```csharp
public string PasswordField { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

secret

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 190](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L190)

<a id="requestfields"></a>

### RequestFields

Gets or sets further fields sent with the token or login request, such as an audience or a grant type an API spells differently.

```csharp
public SortedList<string, string>? RequestFields { get; set; }
```

**Type:** [SortedList](https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2 "System.Collections.Generic.SortedList<TKey, TValue>")&lt;[string](https://learn.microsoft.com/dotnet/api/system.string "System.String"), [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")&gt;?

**Example**

{ audience: "https://api.contoso.com", grant\_type: client\_credentials }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 197](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L197)

<a id="requestformat"></a>

### RequestFormat

Gets or sets how the credentials of the token request are encoded. Defaults to `Form`.

```csharp
public TokenRequestFormat RequestFormat { get; set; }
```

**Type:** [TokenRequestFormat](TokenRequestFormat.md "PenguinConverters.Syntra.Provider.RESTful.Source.TokenRequestFormat")

**Example**

Json

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 148](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L148)

<a id="scheme"></a>

### Scheme

Gets or sets the scheme a token is presented under, which prefixes the header value. Defaults to `Bearer`; an API that names its own scheme, such as `AR-JWT`, sets it here. An empty value presents the token with no prefix.

```csharp
public string Scheme { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

AR-JWT

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 117](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L117)

<a id="scope"></a>

### Scope

Gets or sets the scope requested by a client credentials grant.

```csharp
public string? Scope { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

https://api.contoso.com/.default

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 154](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L154)

<a id="secondarykey"></a>

### SecondaryKey

Gets or sets the second half of a composite fixed credential, substituted for `{1}` of [`AuthenticationSettings.ValueFormat`](#valueformat). An API that identifies a caller by an access key and a secret key in one header needs it.

```csharp
public Secret? SecondaryKey { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "&lt;ciphertext&gt;", Protected: true }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 94](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L94)

<a id="tokenendpoint"></a>

### TokenEndPoint

Gets or sets the endpoint a token is requested from, absolute or relative to the base URL. Required by [`AuthenticationMode.ClientCredentials`](AuthenticationMode.md#clientcredentials) and [`AuthenticationMode.Session`](AuthenticationMode.md#session).

```csharp
public string? TokenEndPoint { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

https://login.contoso.com/oauth2/token

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 133](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L133)

<a id="tokenlifetimeseconds"></a>

### TokenLifetimeSeconds

Gets or sets the lifetime in seconds a token is cached for when the response states none. Defaults to `3000`.

```csharp
public int TokenLifetimeSeconds { get; set; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

**Example**

3600

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 176](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L176)

<a id="tokenpath"></a>

### TokenPath

Gets or sets the path to the token within the token response, such as `access_token`. Leaving it unset treats the whole response body as the token, which is how a login endpoint that answers with a bare string behaves.

```csharp
public string? TokenPath { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")?

**Example**

access\_token

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 162](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L162)

<a id="username"></a>

### Username

Gets or sets the username for [`AuthenticationMode.Basic`](AuthenticationMode.md#basic) and [`AuthenticationMode.Session`](AuthenticationMode.md#session).

```csharp
public Secret? Username { get; set; }
```

**Type:** [Secret](../PenguinConverters.Keyra.Settings/Secret.md "PenguinConverters.Keyra.Settings.Secret")?

**Example**

{ Value: "svc-syntra", Protected: false }

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 59](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L59)

<a id="usernamefield"></a>

### UsernameField

Gets or sets the field name the username is sent under in a login request. Defaults to `username`.

```csharp
public string UsernameField { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

login

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 183](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L183)

<a id="valueformat"></a>

### ValueFormat

Gets or sets the composite format the credential value is built with, where `{0}` is [`AuthenticationSettings.Key`](#key) and `{1}` is [`AuthenticationSettings.SecondaryKey`](#secondarykey). Defaults to `{0}`. Consulted for [`AuthenticationMode.ApiKey`](AuthenticationMode.md#apikey).

```csharp
public string ValueFormat { get; set; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

**Example**

"accesskey={0};secretkey={1};"

Source: [Provider.RESTful/Source/AuthenticationSettings.cs line 125](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/AuthenticationSettings.cs#L125)
