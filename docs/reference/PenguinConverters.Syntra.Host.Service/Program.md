# PenguinConverters.Syntra.Host.Service.Program class

Namespace: [PenguinConverters.Syntra.Host.Service](README.md)  
Assembly: [svcsyntra](../assemblies/svcsyntra.md)  
Source: [Host.Service/Program.cs line 12](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Host.Service/Program.cs#L12)

Entry point for the Syntra background service host. Supports running as a Windows Service or a Linux systemd daemon.

```csharp
public static class Program
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Program  

## Methods

| Name | Description |
|---|---|
| [Main(string\[\])](#main-system-string) | Configures and starts the generic host with Windows Service and systemd support. |

<a id="main-system-string"></a>

### Main(string\[\])

Configures and starts the generic host with Windows Service and systemd support.

```csharp
public static void Main(string[] args)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `args` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | Command-line arguments passed to the host builder. |

Source: [Host.Service/Program.cs line 20](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Host.Service/Program.cs#L20)
