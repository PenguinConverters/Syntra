using PenguinConverters.Syntra.ActiveDirectory.Ldap;
using PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests;

[TestFixture]
public class NetlogonResponseTests
{
    #region Methods

    private static byte[] CreateResponse(string domainControllerSite, string? clientSite)
    {
        FakeDirectory directory = new FakeDirectory().SetSites(domainControllerSite, clientSite);
        ILdapClient client = directory.CreateClient();

        SearchPage page = client
            .SearchAsync(
                new SearchQuery(string.Empty, "(objectClass=*)", System.DirectoryServices.Protocols.SearchScope.Base, ["netlogon"], 0, false),
                null,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        return page.Entries[0].Attributes["netlogon"][0];
    }

    [Test]
    public void TryParse_ClientInTheSiteOfTheDomainController_ReadsBothSitesThroughTheCompressionPointer()
    {
        //Arrange
        byte[] value = CreateResponse("Headquarters", "Headquarters");

        //Act
        bool parsed = NetlogonResponse.TryParse(value, out NetlogonResponse? response);

        //Assert
        Assert.That(parsed, Is.True);
        Assert.That(response!.DnsDomainName, Is.EqualTo("example.com"));
        Assert.That(response.DnsHostName, Is.EqualTo("dc01.example.com"));
        Assert.That(response.DomainControllerSiteName, Is.EqualTo("Headquarters"));
        Assert.That(response.ClientSiteName, Is.EqualTo("Headquarters"));
    }

    [Test]
    public void TryParse_ClientInAnotherSite_ReadsEachSite()
    {
        //Arrange
        byte[] value = CreateResponse("Headquarters", "Branch");

        //Act
        NetlogonResponse.TryParse(value, out NetlogonResponse? response);

        //Assert
        Assert.That(response!.DomainControllerSiteName, Is.EqualTo("Headquarters"));
        Assert.That(response.ClientSiteName, Is.EqualTo("Branch"));
    }

    [Test]
    public void TryParse_ClientWithoutSite_LeavesTheClientSiteEmpty()
    {
        //Arrange
        byte[] value = CreateResponse("Headquarters", null);

        //Act
        NetlogonResponse.TryParse(value, out NetlogonResponse? response);

        //Assert
        Assert.That(response!.DomainControllerSiteName, Is.EqualTo("Headquarters"));
        Assert.That(response.ClientSiteName, Is.Null);
    }

    [Test]
    public void TryParse_TruncatedOrForeignValue_IsRejected()
    {
        //Arrange
        byte[] truncated = CreateResponse("Headquarters", "Branch")[..40];
        byte[] foreign = CreateResponse("Headquarters", "Branch");
        foreign[0] = 19;
        byte[] looping = [23, 0, 0, 0, 0, 0, 0, 0, .. new byte[16], 0xC0, 24];

        //Act
        bool truncatedParsed = NetlogonResponse.TryParse(truncated, out _);
        bool foreignParsed = NetlogonResponse.TryParse(foreign, out _);
        bool loopingParsed = NetlogonResponse.TryParse(looping, out _);
        bool emptyParsed = NetlogonResponse.TryParse(null, out _);

        //Assert
        Assert.That(truncatedParsed, Is.False);
        Assert.That(foreignParsed, Is.False);
        Assert.That(loopingParsed, Is.False);
        Assert.That(emptyParsed, Is.False);
    }

    [Test]
    public void Order_ServiceRecords_PutsLowerPriorityFirstAndKeepsEveryHostOnce()
    {
        //Arrange
        List<(string Host, int Priority, int Weight)> records =
        [
            ("far.example.com", 10, 100),
            ("near1.example.com", 0, 100),
            ("near2.example.com", 0, 0),
            ("near1.example.com", 0, 100)
        ];

        //Act
        IReadOnlyList<string> ordered = DomainNameResolver.Order(records);

        //Assert
        Assert.That(ordered, Has.Count.EqualTo(3));
        Assert.That(ordered[2], Is.EqualTo("far.example.com"));
        Assert.That(ordered.Take(2), Is.EquivalentTo(new[] { "near1.example.com", "near2.example.com" }));
    }

    #endregion
}
