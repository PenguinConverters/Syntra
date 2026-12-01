namespace PenguinConverters.Syntra.Core.Mapping;

/// <summary>
/// Resolves the value a placeholder name stands for.
/// </summary>
/// <param name="name">The placeholder name.</param>
/// <param name="value">When the delegate returns <c>true</c>, the value.</param>
/// <returns><c>true</c> when the name could be resolved.</returns>
public delegate bool PlaceholderResolver(string name, out object? value);
