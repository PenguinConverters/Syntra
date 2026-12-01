namespace PenguinConverters.Syntra.Provider.AzureResources;

/// <summary>
/// Azure Resources source provider, reading management groups, subscriptions, resource groups,
/// resources and whatever else Azure Resource Manager lists below them.
/// </summary>
/// <remarks>
/// Everything this connector does is configuration against <see cref="RESTful.Provider"/>: the
/// client credentials grant, the response shape, and the walk from one level of Azure objects to
/// the next. Naming the configuration type is all that is left.
/// </remarks>
public class Provider : RESTful.Provider
{
    #region Methods

    /// <inheritdoc />
    protected override RESTful.Source.Configuration? ReadConfiguration()
    {
        return DeserializeConfiguration<Source.Configuration>();
    }

    #endregion
}
