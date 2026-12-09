# PenguinConverters.Syntra.Api.OData namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [ContinuationToken](ContinuationToken.md "PenguinConverters.Syntra.Api.OData.ContinuationToken") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The position a page continues from. It holds the position only: the filter, the ordering and the selection travel in the link beside it, so no state is kept between two pages. |
| [EdmModelFactory](EdmModelFactory.md "PenguinConverters.Syntra.Api.OData.EdmModelFactory") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Builds entity data models from database objects. |
| [QueryOptions](QueryOptions.md "PenguinConverters.Syntra.Api.OData.QueryOptions") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The query options of a read, parsed against the shape of the object that is read. |
| [ReadStatement](ReadStatement.md "PenguinConverters.Syntra.Api.OData.ReadStatement") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | A composed read: the statement, its parameters, and what is needed to turn its result into a page and the links to the neighbouring pages. |
| [ReadStatementBuilder](ReadStatementBuilder.md "PenguinConverters.Syntra.Api.OData.ReadStatementBuilder") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Composes the statement of a read. The statement is one parameterised `SELECT` over the table, view or table-valued function: names come from the catalog and are quoted, values are parameters of the type of the column or parameter they belong to. |
| [ResourcePath](ResourcePath.md "PenguinConverters.Syntra.Api.OData.ResourcePath") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | The part of a request address that follows the root of the API: the object, and either the arguments of a function or the key of one row. |
| [SortColumn](SortColumn.md "PenguinConverters.Syntra.Api.OData.SortColumn") | record | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | A column rows are ordered by, and the direction. |
| [SqlFilterTranslator](SqlFilterTranslator.md "PenguinConverters.Syntra.Api.OData.SqlFilterTranslator") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Translates a parsed filter into a condition of a statement. Every value becomes a parameter of the type of the column it is compared with, and every name is one the catalog returned. |
| [SqlParameterList](SqlParameterList.md "PenguinConverters.Syntra.Api.OData.SqlParameterList") | class | [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md) | Collects the parameters of a statement while it is composed and names them. |
