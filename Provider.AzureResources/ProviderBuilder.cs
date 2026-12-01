namespace PenguinConverters.Syntra.Provider.AzureResources;

/// <summary>
/// Builds an Azure Resources <see cref="Provider"/>.
/// </summary>
public class ProviderBuilder : RESTful.ProviderBuilder
{
    #region Methods

    /// <inheritdoc />
    protected override RESTful.Provider CreateProvider()
    {
        return new Provider();
    }

    #endregion
}
