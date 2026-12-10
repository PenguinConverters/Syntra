# PenguinConverters.Syntra.Host.Console.Program class

Namespace: [PenguinConverters.Syntra.Host.Console](README.md)  
Assembly: [CMDSYNTRA](../assemblies/CMDSYNTRA.md)  
Source: [Host.Console/Program.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Console/Program.cs#L11)

Entry point for the Syntra console host application.

```csharp
public static class Program
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → Program  

## Methods

| Name | Description |
|---|---|
| [Main(string\[\])](#main-system-string) | Main entry point. Parses command-line arguments and runs the synchronization worker. |

<a id="main-system-string"></a>

### Main(string\[\])

Main entry point. Parses command-line arguments and runs the synchronization worker.

```csharp
public static Task<int> Main(string[] args)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `args` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")[] | Command-line arguments: - `--configuration={file}` - Path to the YAML configuration file (required). - `--schema` - Runs the schema designer instead of the target: reads the source and reports the schema it recommends. - `--mssql` - With `--schema`, adds a Microsoft SQL Server table definition to the report. - `--key={property[,property]}` - With `--schema`, the properties that identify an entity. - `--table={name}` - With `--schema`, the name of the table the proposal is made for. - `--sample={count}` - With `--schema`, the number of entities to analyse; all when left out. - `--margin={percent}` - With `--schema`, the room a recommended length leaves above the longest value. |

**Returns:** [Task](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task-1 "System.Threading.Tasks.Task<TResult>")&lt;[int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")&gt; - Exit code: 0 for success, 1 for failure.

Source: [Host.Console/Program.cs line 47](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Host.Console/Program.cs#L47)
