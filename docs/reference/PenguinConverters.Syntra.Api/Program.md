# PenguinConverters.Syntra.Api.Program class

Namespace: [PenguinConverters.Syntra.Api](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Program.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Program.cs#L19)

Entry point of the Syntra REST API. The API exposes the tables, views, table-valued functions and stored procedures of one database, on a database session that belongs to the caller.

```csharp
public static class Program
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Program  

## Methods

| Name | Description |
|---|---|
| [ConfigureServices(WebApplicationBuilder)](#configureservices-microsoft-aspnetcore-builder-webapplicationbuilder) | Registers the services of the application. |
| [Main(string\[\])](#main-system-string) | Starts the application. |

<a id="configureservices-microsoft-aspnetcore-builder-webapplicationbuilder"></a>

### ConfigureServices(WebApplicationBuilder)

Registers the services of the application.

```csharp
public static void ConfigureServices(WebApplicationBuilder builder)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `builder` | [WebApplicationBuilder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.webapplicationbuilder "Microsoft.AspNetCore.Builder.WebApplicationBuilder") | The application builder. |

**Exceptions**

| Exception | Condition |
|---|---|
| [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception "System.InvalidOperationException") | The way callers authenticate and the way they are carried into the database do not belong together. |

Source: [Api/Program.cs line 74](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Program.cs#L74)

<a id="main-system-string"></a>

### Main(string\[\])

Starts the application.

```csharp
public static void Main(string[] args)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `args` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | Command-line arguments. |

Source: [Api/Program.cs line 27](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Program.cs#L27)
