using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Provider.RESTful.Source;
using PenguinConverters.Syntra.Provider.RESTful.Tests;

namespace PenguinConverters.Syntra.Provider.AzureResources.Tests;

[TestFixture]
public class ProviderTests
{
    #region Constants

    private const string Root = "https://management.azure.com";

    #endregion

    #region Methods

    /// <summary>
    /// Creates the walk from subscriptions to their resource groups and on to the resources in
    /// them.
    /// </summary>
    /// <returns>The configuration, with the defaults applied the way the builder applies them.</returns>
    private static Source.Configuration CreateWalk()
    {
        Source.Configuration configuration = new Source.Configuration
        {
            TenantId = "contoso.example",
            EndPoint = "subscriptions",
            Parameters = new SortedList<string, object> { { "api-version", "2022-12-01" } },
            Properties = new SortedList<string, object>
            {
                { "subscription", "<%id%>" },
                { "subscriptionId", "<%subscriptionId%>" }
            },
            MaxDegreeOfParallelism = 1,
            Children =
            [
                new RESTful.Source.Configuration
                {
                    EndPoint = "<%subscription%>/resourcegroups",
                    Properties = new SortedList<string, object>
                    {
                        { "resourceGroupId", "<%id%>" },
                        { "resourceGroup", "<%name%>" },
                        { "location", "<%location%>" }
                    },
                    MaxDegreeOfParallelism = 1,
                    Children =
                    [
                        new RESTful.Source.Configuration
                        {
                            EndPoint = "<%resourceGroupId%>/resources",
                            Parameters = new SortedList<string, object>
                            {
                                { "api-version", "2021-04-01" },
                                { "$filter", "resourceGroup eq '<%resourceGroup%>'" }
                            }
                        }
                    ]
                }
            ]
        };

        configuration.ApplyDefaults();

        return configuration;
    }

    /// <summary>
    /// Answers the walk of <see cref="CreateWalk"/>: two subscriptions, one resource group each,
    /// and the resources of the first on two pages.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The response.</returns>
    private static HttpResponseMessage Answer(HttpRequestMessage request)
    {
        string path = request.RequestUri!.AbsolutePath;
        string query = Uri.UnescapeDataString(request.RequestUri.Query);

        if (path == "/subscriptions")
        {
            return StubHttpMessageHandler.Json("""
                {"value":[
                  {"id":"/subscriptions/1111","subscriptionId":"1111","displayName":"Production"},
                  {"id":"/subscriptions/2222","subscriptionId":"2222","displayName":"Test"}]}
                """);
        }

        if (path.EndsWith("/resourcegroups", StringComparison.Ordinal))
        {
            string subscription = path.Split('/')[2];

            return StubHttpMessageHandler.Json(
                $$"""{"value":[{"id":"/subscriptions/{{subscription}}/resourceGroups/rg {{subscription}}","name":"rg {{subscription}}","location":"westeurope"}]}""");
        }

        if (path.Contains("/subscriptions/1111/", StringComparison.Ordinal) && !query.Contains("$skiptoken", StringComparison.Ordinal))
        {
            return StubHttpMessageHandler.Json($$"""
                {"value":[{"id":"/subscriptions/1111/resourceGroups/rg 1111/providers/Microsoft.Storage/storageAccounts/sa1","name":"sa1","location":"northeurope"}],
                 "nextLink":"{{Root}}/subscriptions/1111/resourceGroups/rg%201111/resources?api-version=2021-04-01&$skiptoken=next"}
                """);
        }

        if (path.Contains("/subscriptions/1111/", StringComparison.Ordinal))
        {
            return StubHttpMessageHandler.Json(
                """{"value":[{"id":"/subscriptions/1111/resourceGroups/rg 1111/providers/Microsoft.KeyVault/vaults/kv1","name":"kv1"}]}""");
        }

        return StubHttpMessageHandler.Json(
            """{"value":[{"id":"/subscriptions/2222/resourceGroups/rg 2222/providers/Microsoft.Network/virtualNetworks/vn1","name":"vn1"}]}""");
    }

    [Test]
    public void Configuration_CarriesTheDefaultsAzureResourceManagerNeedsOnEveryLevel()
    {
        //Arrange
        //Act
        Source.Configuration configuration = CreateWalk();
        RESTful.Source.Configuration resourceGroups = configuration.Children![0];
        RESTful.Source.Configuration resources = resourceGroups.Children![0];

        //Assert
        Assert.That(configuration.GetBaseUrl(), Is.EqualTo(Root));
        Assert.That(configuration.Authentication!.Mode, Is.EqualTo(AuthenticationMode.ClientCredentials));
        Assert.That(configuration.Authentication.Scope, Is.EqualTo("https://management.azure.com/.default"));

        foreach (RESTful.Source.Configuration level in new[] { configuration, resourceGroups, resources })
        {
            Assert.That(level.ResultPath, Is.EqualTo("value"));
            Assert.That(level.IdentityProperty, Is.EqualTo("id"));
            Assert.That(level.Pagination!.Mode, Is.EqualTo(PaginationMode.NextLink));
            Assert.That(level.Pagination.NextLinkPath, Is.EqualTo("nextLink"));
        }

        Assert.That(configuration.Parameters!["api-version"], Is.EqualTo("2022-12-01"));
        Assert.That(resourceGroups.Parameters!["api-version"], Is.EqualTo("2020-01-01"));
        Assert.That(resources.Parameters!["api-version"], Is.EqualTo("2021-04-01"));
    }

    [Test]
    public async Task RetrieveAsync_WalksFromSubscriptionToResourceGroupToResource()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler((request, _) => Answer(request));
        using Provider provider = Build(transport, CreateWalk());

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "name", "Source:TenantId");

        //Assert
        Assert.That(entities.Select(entity => entity["name"]), Is.EqualTo(new[] { "sa1", "kv1", "vn1" }));
        Assert.That(entities[0].Identifier, Is.EqualTo("/subscriptions/1111/resourceGroups/rg 1111/providers/Microsoft.Storage/storageAccounts/sa1"));
        Assert.That(entities.Select(entity => entity["subscriptionId"]), Is.EqualTo(new[] { "1111", "1111", "2222" }));
        Assert.That(entities.Select(entity => entity["resourceGroup"]), Is.EqualTo(new[] { "rg 1111", "rg 1111", "rg 2222" }));
        Assert.That(entities.Select(entity => entity["Source:TenantId"]), Is.All.EqualTo("contoso.example"));
        Assert.That(entities[0]["location"], Is.EqualTo("northeurope"), "the resource keeps its own value");
        Assert.That(entities[1]["location"], Is.EqualTo("westeurope"), "declared by the resource group");
        Assert.That(entities[0].Properties.ContainsKey("displayName"), Is.False, "what the subscription did not declare is not handed down");
        Assert.That(provider.HadErrors, Is.False);

        Assert.That(transport.RequestUris.Select(Uri.UnescapeDataString), Is.EqualTo(new[]
        {
            $"{Root}/subscriptions?api-version=2022-12-01",
            $"{Root}/subscriptions/1111/resourcegroups?api-version=2020-01-01",
            $"{Root}/subscriptions/1111/resourceGroups/rg 1111/resources?$filter=resourceGroup eq 'rg 1111'&api-version=2021-04-01",
            $"{Root}/subscriptions/1111/resourceGroups/rg 1111/resources?api-version=2021-04-01&$skiptoken=next",
            $"{Root}/subscriptions/2222/resourcegroups?api-version=2020-01-01",
            $"{Root}/subscriptions/2222/resourceGroups/rg 2222/resources?$filter=resourceGroup eq 'rg 2222'&api-version=2021-04-01"
        }));
        Assert.That(transport.RequestUris[2], Does.Contain("/resourceGroups/rg%201111/resources"));
    }

    [Test]
    public async Task RetrieveAsync_OneLevelFailsForOneParent_CompletesWithTheRestAndReportsErrors()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler((request, _) =>
            request.RequestUri!.AbsolutePath.StartsWith("/subscriptions/1111/resourcegroups", StringComparison.Ordinal)
                ? StubHttpMessageHandler.Json("""{"error":{"code":"AuthorizationFailed"}}""", HttpStatusCode.Forbidden)
                : Answer(request));
        using Provider provider = Build(transport, CreateWalk());

        //Act
        List<IEntity> entities = await CollectAsync(provider);

        //Assert
        Assert.That(entities.Select(entity => entity["name"]), Is.EqualTo(new[] { "vn1" }));
        Assert.That(provider.HadErrors, Is.True);
        Assert.That(provider.Metadata, Is.Null);
    }

    [Test]
    public async Task RetrieveAsync_EndPointAnsweringWithOneObject_ReadsItWhenTheResultPathIsEmpty()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler(
            """{"id":"/subscriptions/1111","subscriptionId":"1111","displayName":"Production"}""");
        Source.Configuration configuration = new Source.Configuration { EndPoint = "subscriptions/1111", ResultPath = string.Empty };
        configuration.ApplyDefaults();
        using Provider provider = Build(transport, configuration);

        //Act
        List<IEntity> entities = await CollectAsync(provider);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(1));
        Assert.That(entities[0].Identifier, Is.EqualTo("/subscriptions/1111"));
        Assert.That(entities[0]["displayName"], Is.EqualTo("Production"));
    }

    [Test]
    public void ProviderBuilder_SectionNamingTenantAndClient_RequestsItsTokenFromThatTenant()
    {
        //Arrange
        ProviderBuilder builder = new ProviderBuilder();

        builder.AddLogger(NullLogger.Instance);
        builder.AddDeserializer((bytes, type) =>
            System.Text.Json.JsonSerializer.Deserialize(Encoding.UTF8.GetString(bytes), type)!);
        builder.AddConfiguration(Encoding.UTF8.GetBytes(
            """
            {
              "TenantId": "contoso.example",
              "ClientId": "11111111-2222-3333-4444-555555555555",
              "ClientSecret": { "Value": "secret" },
              "ApiVersion": "2022-12-01",
              "EndPoint": "subscriptions",
              "Properties": { "subscription": "<%id%>" },
              "Children": [ { "EndPoint": "<%subscription%>/resourcegroups" } ]
            }
            """));

        //Act
        Provider provider = (Provider)builder.Build();
        AuthenticationSettings authentication = provider.Configuration!.Authentication!;

        //Assert
        Assert.That(provider.Configuration, Is.InstanceOf<Source.Configuration>());
        Assert.That(authentication.Mode, Is.EqualTo(AuthenticationMode.ClientCredentials));
        Assert.That(authentication.TokenEndPoint, Is.EqualTo("https://login.microsoftonline.com/contoso.example/oauth2/v2.0/token"));
        Assert.That(authentication.ClientId!.Value, Is.EqualTo("11111111-2222-3333-4444-555555555555"));
        Assert.That(authentication.ClientSecret!.Value, Is.EqualTo("secret"));
        Assert.That(provider.Configuration.Parameters!["api-version"], Is.EqualTo("2022-12-01"));
        Assert.That(provider.Configuration.Children![0].Parameters!["api-version"], Is.EqualTo("2022-12-01"));
        Assert.That(provider.Configuration.Children[0].ResultPath, Is.EqualTo("value"));

        provider.Dispose();
    }

    /// <summary>
    /// Builds a provider reading through a stub transport.
    /// </summary>
    /// <param name="transport">The transport answering the requests.</param>
    /// <param name="configuration">The endpoint configuration.</param>
    /// <returns>The provider.</returns>
    private static Provider Build(StubHttpMessageHandler transport, Source.Configuration configuration)
    {
        Provider provider = new Provider
        {
            Configuration = configuration,
            RestClient = new RestClient(new HttpClient(transport), NullLogger.Instance)
        };

        provider.SetLogger(NullLogger.Instance);

        return provider;
    }

    /// <summary>
    /// Drains a retrieval.
    /// </summary>
    /// <param name="provider">The provider to read.</param>
    /// <param name="properties">The properties the consumer asks for.</param>
    /// <returns>Every entity the retrieval produced.</returns>
    private static async Task<List<IEntity>> CollectAsync(Provider provider, params string[] properties)
    {
        List<IEntity> entities = [];

        await foreach (IEntity entity in provider.RetrieveAsync(properties))
        {
            entities.Add(entity);
        }

        return entities;
    }

    #endregion
}
