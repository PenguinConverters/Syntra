# PenguinConverters.Syntra.Provider.Tufin.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Tufin.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tufin](../assemblies/PenguinConverters.Syntra.Provider.Tufin.md)  
Source: [Provider.Tufin/Source/Configuration.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Source/Configuration.cs#L20)

Configuration for the Tufin source provider.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

Tufin answers with a JSON object that nests its collection two levels deep under names that vary per endpoint - `devices.device`, `policies.policy`, `rules.rule` - so [`Configuration.ResultPath`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#resultpath) is set per endpoint rather than defaulted here.

Most of what a Tufin read needs is nesting: a device is only the key to its policies, and a policy only the key to its rules. That is [`Configuration.Children`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#children), addressed through `<%property%>` placeholders, and needs no code.

## Constructors

| Name | Description |
|---|---|
| [Configuration()](#ctor) | Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults a Tufin appliance needs. Every one of them may be overridden by the configuration file. |

<a id="ctor"></a>

### Configuration()

Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults a Tufin appliance needs. Every one of them may be overridden by the configuration file.

```csharp
public Configuration()
```

Source: [Provider.Tufin/Source/Configuration.cs line 37](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Source/Configuration.cs#L37)

## Fields

| Name | Description |
|---|---|
| [DefaultIdentityProperty](#defaultidentityproperty) | Property holding the identity of a Tufin object. |

<a id="defaultidentityproperty"></a>

### DefaultIdentityProperty

Property holding the identity of a Tufin object.

```csharp
public const string DefaultIdentityProperty = "id"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Tufin/Source/Configuration.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Source/Configuration.cs#L27)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |

<a id="applydefaults"></a>

### ApplyDefaults()

Re-applies this connector's defaults after a configuration file has been deserialized over it.

```csharp
public override void ApplyDefaults()
```

Overrides: [`Configuration.ApplyDefaults`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#applydefaults)

**Remarks**

A deserializer fills an object it is given rather than merging into one, so a nested section a configuration file mentions arrives whole and replaces what the constructor put there. A file naming nothing but a username and a password under [`Configuration.Authentication`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#authentication) would therefore also silently discard the authentication mode the connector defaults to, and its requests would go out anonymous.

A derived configuration overrides this to restore the defaults of any nested section it sets, filling in only what is still unset so that a configured value always wins. It runs once, after deserialization, whichever serializer the host uses.

Source: [Provider.Tufin/Source/Configuration.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.Tufin/Source/Configuration.cs#L47)
