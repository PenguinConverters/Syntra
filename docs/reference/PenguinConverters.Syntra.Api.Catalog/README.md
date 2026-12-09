# PenguinConverters.Syntra.Api.Catalog namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [CatalogCache](CatalogCache.md "PenguinConverters.Syntra.Api.Catalog.CatalogCache") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Holds the shape of database objects between requests. A shape is the same for every caller; whether a caller may use the object is decided by the database on each execution, so a held shape grants nothing. A held shape is only handed to a caller the database lets see the object, so it never reveals an object, its columns or its parameters to anyone else. |
| [CatalogColumn](CatalogColumn.md "PenguinConverters.Syntra.Api.Catalog.CatalogColumn") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | A column of a table, a view or a table-valued function. |
| [CatalogObject](CatalogObject.md "PenguinConverters.Syntra.Api.Catalog.CatalogObject") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The shape of a database object the API exposes, as the database catalog declares it. |
| [CatalogObjectKind](CatalogObjectKind.md "PenguinConverters.Syntra.Api.Catalog.CatalogObjectKind") | enum | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The kinds of database object the API exposes. |
| [CatalogParameter](CatalogParameter.md "PenguinConverters.Syntra.Api.Catalog.CatalogParameter") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | A parameter of a table-valued function or a stored procedure. |
| [CatalogReader](CatalogReader.md "PenguinConverters.Syntra.Api.Catalog.CatalogReader") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Reads the shape of database objects from the catalog views, on the session of the caller. The catalog shows a caller only the objects that caller holds a permission on, so what is read is what the caller may reach. |
| [CatalogType](CatalogType.md "PenguinConverters.Syntra.Api.Catalog.CatalogType") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The data type of a column or parameter as the database catalog declares it. |
| [ExtendedProperty](ExtendedProperty.md "PenguinConverters.Syntra.Api.Catalog.ExtendedProperty") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Names of the extended properties that describe a database object to the API. |
| [ProcedureMethod](ProcedureMethod.md "PenguinConverters.Syntra.Api.Catalog.ProcedureMethod") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Decides which HTTP method a stored procedure answers to. |
| [SqlIdentifier](SqlIdentifier.md "PenguinConverters.Syntra.Api.Catalog.SqlIdentifier") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Writes database identifiers into statements and into the names the API exposes. |
