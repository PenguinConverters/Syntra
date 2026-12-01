using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Provider.EntraID.Source;
using PenguinConverters.Syntra.Provider.RESTful.Tests;

namespace PenguinConverters.Syntra.Provider.EntraID.Tests;

[TestFixture]
public class ProviderTests
{
    #region Constants

    private const string Root = "https://graph.microsoft.com/v1.0";

    #endregion

    #region Methods

    private static Provider Build(StubHttpMessageHandler transport, Configuration configuration)
    {
        configuration.TenantId ??= "contoso.example";
        configuration.MaxDegreeOfParallelism = 1;

        Provider provider = new Provider
        {
            Configuration = configuration,
            GraphClient = new GraphClient(new HttpClient(transport), NullLogger.Instance)
        };

        provider.SetLogger(NullLogger.Instance);

        return provider;
    }

    private static async Task<List<IEntity>> CollectAsync(Provider provider, params string[] properties)
    {
        List<IEntity> entities = [];

        await foreach (IEntity entity in provider.RetrieveAsync(properties))
        {
            entities.Add(entity);
        }

        return entities;
    }

    [Test]
    public async Task RetrieveAsync_Objects_AreNotStampedWithAnythingThatWasNotAskedFor()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler("""{"value":[{"id":"g1","displayName":"Staff"}]}""");
        Provider provider = Build(transport, new Configuration { EndPoint = "groups" });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "displayName");

        //Assert
        Assert.That(entities[0].Identifier, Is.EqualTo("g1"));
        Assert.That(entities[0].Properties.Keys, Is.EquivalentTo(new[] { "id", "displayName" }));
        Assert.That(transport.RequestUris[0], Is.EqualTo($"{Root}/groups"));
    }

    [Test]
    public async Task RetrieveAsync_ConsumerAskingForTheTenant_ReceivesItFromTheSettings()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler("""{"value":[{"id":"g1"}]}""");
        Provider provider = Build(transport, new Configuration { EndPoint = "groups" });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "Source:TenantId");

        //Assert
        Assert.That(entities[0]["Source:TenantId"], Is.EqualTo("contoso.example"));
    }

    [Test]
    public async Task RetrieveAsync_FullWithRequestedChild_RequestsItPerObjectAndHandsDownWhatWasDeclared()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler((request, _) =>
            request.RequestUri!.AbsolutePath.EndsWith("/groups", StringComparison.Ordinal)
                ? StubHttpMessageHandler.Json("""{"value":[{"id":"g 1","displayName":"Staff"},{"id":"g2","displayName":"Admins"}]}""")
                : request.RequestUri.AbsolutePath.Contains("g2", StringComparison.Ordinal)
                    ? StubHttpMessageHandler.Json("""{"value":[]}""")
                    : StubHttpMessageHandler.Json("""{"value":[{"id":"u1","@odata.type":"#microsoft.graph.user"},{"id":"u2","@odata.type":"#microsoft.graph.group"}]}"""));

        Provider provider = Build(transport, new Configuration
        {
            EndPoint = "groups",
            Properties = new SortedList<string, object> { { "objectId", "<%id%>" }, { "tenantId", "<%Source:TenantId%>" } },
            Children = [new Configuration { EndPoint = "groups/<%objectId%>/members" }]
        });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "objectId", "tenantId", "@odata.type");

        //Assert
        Assert.That(entities.Select(entity => entity.Identifier), Is.EqualTo(new[] { "u1", "u2" }));
        Assert.That(entities.Select(entity => entity["objectId"]), Is.All.EqualTo("g 1"));
        Assert.That(entities.Select(entity => entity["tenantId"]), Is.All.EqualTo("contoso.example"));
        Assert.That(entities[1]["@odata.type"], Is.EqualTo("#microsoft.graph.group"));
        Assert.That(entities[0].Properties.ContainsKey("displayName"), Is.False);
        Assert.That(transport.RequestUris.Select(Uri.UnescapeDataString), Is.EqualTo(new[]
        {
            $"{Root}/groups?$select=id",
            $"{Root}/groups/g 1/members?$select=id",
            $"{Root}/groups/g2/members?$select=id"
        }));
        Assert.That(transport.RequestUris[1], Does.Contain("/groups/g%201/members"));
    }

    [Test]
    public async Task RetrieveAsync_DeltaWithPropertyChild_ReadsTheChangesFromTheObjectWithoutARequest()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler("""
            {"value":[
              {"id":"g1","members@delta":[{"id":"u1","@odata.type":"#microsoft.graph.user"},{"id":"u2","@removed":{"reason":"deleted"}}]},
              {"id":"g2"}],
             "@odata.deltaLink":"https://graph.microsoft.com/v1.0/groups/delta?$deltatoken=next"}
            """);

        Provider provider = Build(transport, new Configuration
        {
            EndPoint = "groups",
            Delta = true,
            Properties = new SortedList<string, object> { { "objectId", "<%id%>" } },
            Children = [new Configuration { Property = "members@delta" }]
        });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "objectId");

        //Assert
        Assert.That(transport.RequestUris, Has.Count.EqualTo(1));
        Assert.That(Uri.UnescapeDataString(transport.RequestUris[0]), Is.EqualTo($"{Root}/groups/delta?$select=id,members"));
        Assert.That(entities.Select(entity => entity.Identifier), Is.EqualTo(new[] { "u1", "u2" }));
        Assert.That(entities.Select(entity => entity["objectId"]), Is.All.EqualTo("g1"));
        Assert.That(entities.Select(entity => entity.State), Is.EqualTo(new[] { EntityState.Updated, EntityState.Deleted }));
        Assert.That(provider.Metadata, Is.Not.Null);
    }

    [Test]
    public async Task RetrieveAsync_PropertiesToLoad_ReplacesWhatWouldBeLoaded()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler("""{"value":[{"id":"g1","members":[{"id":"u1"}]}]}""");

        Provider provider = Build(transport, new Configuration
        {
            EndPoint = "groups",
            PropertiesToLoad = ["id", "displayName", "members"],
            Properties = new SortedList<string, object> { { "objectId", "<%id%>" } },
            Children = [new Configuration { Property = "members" }]
        });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id", "objectId");

        //Assert
        Assert.That(Uri.UnescapeDataString(transport.RequestUris[0]), Is.EqualTo($"{Root}/groups?$select=id,displayName,members"));
        Assert.That(entities.Single().Identifier, Is.EqualTo("u1"));
    }

    [Test]
    public void RetrieveAsync_ChildReferringToWhatTheEndpointDidNotDeclare_FailsBeforeAnythingIsRead()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler("""{"value":[{"id":"g1"}]}""");

        Provider provider = Build(transport, new Configuration
        {
            EndPoint = "groups",
            Children = [new Configuration { EndPoint = "groups/<%id%>/members" }]
        });

        //Assert
        Assert.That(async () => await CollectAsync(provider, "id"), Throws.InvalidOperationException.With.Message.Contains("<%id%>"));
        Assert.That(transport.RequestUris, Is.Empty);
    }

    [Test]
    public async Task RetrieveAsync_ChildRequestFails_CompletesAndReportsErrors()
    {
        //Arrange
        StubHttpMessageHandler transport = new StubHttpMessageHandler((request, _) =>
            request.RequestUri!.AbsolutePath.EndsWith("/groups", StringComparison.Ordinal)
                ? StubHttpMessageHandler.Json("""{"value":[{"id":"g1"},{"id":"g2"}]}""")
                : request.RequestUri.AbsolutePath.Contains("g1", StringComparison.Ordinal)
                    ? StubHttpMessageHandler.Json("""{"error":{"code":"Forbidden"}}""", System.Net.HttpStatusCode.Forbidden)
                    : StubHttpMessageHandler.Json("""{"value":[{"id":"u9"}]}"""));

        Provider provider = Build(transport, new Configuration
        {
            EndPoint = "groups",
            Properties = new SortedList<string, object> { { "objectId", "<%id%>" } },
            Children = [new Configuration { EndPoint = "groups/<%objectId%>/members" }]
        });

        //Act
        List<IEntity> entities = await CollectAsync(provider, "id");

        //Assert
        Assert.That(entities.Select(entity => entity.Identifier), Is.EqualTo(new[] { "u9" }));
        Assert.That(provider.HadErrors, Is.True);
        Assert.That(provider.Metadata, Is.Null);
    }

    #endregion
}
