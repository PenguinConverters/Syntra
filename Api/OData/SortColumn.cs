using PenguinConverters.Syntra.Api.Catalog;

namespace PenguinConverters.Syntra.Api.OData;

/// <summary>
/// A column rows are ordered by, and the direction.
/// </summary>
/// <param name="Column">The column.</param>
/// <param name="Descending">Whether the largest value comes first.</param>
public sealed record SortColumn(CatalogColumn Column, bool Descending);
