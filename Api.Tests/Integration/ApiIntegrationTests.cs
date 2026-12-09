using System.Net;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;

namespace PenguinConverters.Syntra.Api.Tests.Integration;

/// <summary>
/// Runs the API against a SQL Server LocalDB database and verifies what a caller receives. The
/// fixture is ignored when no LocalDB instance is reachable or the host is not Windows.
/// </summary>
[TestFixture]
[Category("Integration")]
public class ApiIntegrationTests
{
    #region Constants

    /// <summary>
    /// Connection string of the LocalDB instance, without a database.
    /// </summary>
    private const string ServerConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;Connect Timeout=60;Encrypt=false";

    /// <summary>
    /// Number of rows in the sample table.
    /// </summary>
    private const int SampleRows = 250;

    #endregion

    #region Fields

    /// <summary>
    /// Name of the database created for this fixture.
    /// </summary>
    private string _databaseName = string.Empty;

    /// <summary>
    /// The hosted API.
    /// </summary>
    private ApiFactory? _factory;

    /// <summary>
    /// Client of the hosted API.
    /// </summary>
    private HttpClient _client = new HttpClient();

    #endregion

    #region Methods

    /// <summary>
    /// Creates the database, its objects and the hosted API.
    /// </summary>
    [OneTimeSetUp]
    public void CreateDatabase()
    {
        if (!OperatingSystem.IsWindows())
            Assert.Ignore("The fixture needs Windows.");

        _databaseName = "SyntraApiTests_" + Guid.NewGuid().ToString("N");

        try
        {
            using SqlConnection connection = new SqlConnection(ServerConnectionString);
            connection.Open();
            Execute(connection, $"CREATE DATABASE [{_databaseName}];");
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or PlatformNotSupportedException)
        {
            Assert.Ignore($"SQL Server LocalDB is not available: {ex.Message}");
        }

        using (SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName))
        {
            connection.Open();

            foreach (string batch in SampleDatabase.Batches)
                Execute(connection, batch);
        }

        _factory = new ApiFactory(@"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Database=" + _databaseName);
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Disposes the hosted API and drops the database.
    /// </summary>
    [OneTimeTearDown]
    public void DropDatabase()
    {
        _client.Dispose();
        _factory?.Dispose();

        if (_factory is null)
            return;

        SqlConnection.ClearAllPools();

        using SqlConnection connection = new SqlConnection(ServerConnectionString);
        connection.Open();
        Execute(connection,
            $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_databaseName}];");
    }

    /// <summary>
    /// Following the next links of a keyed view returns every row once, in order, and following
    /// the previous links from the last page returns the same pages.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_KeyedView_PagesForwardAndBackwardWithoutLossOrRepetition()
    {
        //Arrange
        List<List<string>> forward = new List<List<string>>();
        List<List<string>> backward = new List<List<string>>();

        //Act
        string? link = "api/VA_S1Sample?$top=40&$select=S1SampleId,Name";
        string? lastPage = null;

        while (link is not null)
        {
            lastPage = link;
            JsonElement page = await GetJsonAsync(link);
            forward.Add(Ids(page));
            link = Link(page, "@odata.nextLink");
        }

        link = lastPage;

        while (link is not null)
        {
            JsonElement page = await GetJsonAsync(link);
            backward.Insert(0, Ids(page));
            link = Link(page, "@syntra.previousLink");
        }

        //Assert
        List<string> all = forward.SelectMany(page => page).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(all, Has.Count.EqualTo(SampleRows / 2));
            Assert.That(all, Is.Unique);
            Assert.That(all, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
            Assert.That(forward.Select(page => page.Count), Is.EqualTo(new[] { 40, 40, 40, 5 }));
            Assert.That(backward.SelectMany(page => page), Is.EqualTo(all));
        });
    }

    /// <summary>
    /// Paging in an ordering that holds NULL values and mixed directions returns every row of
    /// the table once, forwards and backwards.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_OrderedByNullableColumn_PagesEveryRowOnceInBothDirections()
    {
        //Arrange
        List<string> forward = new List<string>();
        List<string> backward = new List<string>();
        List<string> expected = Query<string>(
            "SELECT S1SampleId FROM dbo.S1Sample ORDER BY Category DESC, Amount ASC, S1SampleId ASC");

        //Act
        string? link = "api/S1Sample?$top=33&$orderby=Category desc,Amount";
        string? lastPage = null;

        while (link is not null)
        {
            lastPage = link;
            JsonElement page = await GetJsonAsync(link);
            forward.AddRange(Ids(page));
            link = Link(page, "@odata.nextLink");
        }

        link = lastPage;

        while (link is not null)
        {
            JsonElement page = await GetJsonAsync(link);
            backward.InsertRange(0, Ids(page));
            link = Link(page, "@syntra.previousLink");
        }

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(forward, Is.EqualTo(expected));
            Assert.That(backward, Is.EqualTo(expected));
        });
    }

    /// <summary>
    /// A filter is applied by the database and the count states the matching rows.
    /// </summary>
    /// <param name="filter">The filter of the request.</param>
    /// <param name="where">The condition that selects the same rows in the database.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("Category eq 'A' and Amount gt 100", "Category = 'A' AND Amount > 100")]
    [TestCase("Category eq null", "Category IS NULL")]
    [TestCase("contains(Name,'Item 01')", "Name LIKE '%Item 01%'")]
    [TestCase("startswith(Name,'Item 2') or Active eq false", "Name LIKE 'Item 2%' OR Active = 0")]
    [TestCase("Category in ('A','C') and not Active", "Category IN ('A','C') AND Active = 0")]
    [TestCase("Created ge 2026-01-01T02:00:00Z", "Created >= '2026-01-01T02:00:00'")]
    [TestCase("100 lt Amount", "Amount > 100")]
    public async Task Get_WithFilter_ReturnsTheRowsTheDatabaseSelects(string filter, string where)
    {
        //Arrange
        List<string> expected = Query<string>($"SELECT S1SampleId FROM dbo.S1Sample WHERE {where} ORDER BY S1SampleId");

        //Act
        JsonElement page = await GetJsonAsync(
            $"api/S1Sample?$top=1000&$count=true&$filter={Uri.EscapeDataString(filter)}");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Ids(page), Is.EqualTo(expected));
            Assert.That(page.GetProperty("@odata.count").GetInt64(), Is.EqualTo(expected.Count));
        });
    }

    /// <summary>
    /// A reader that remembers the row version it last saw receives exactly the rows changed
    /// since, in the order they changed.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_FilteredAndOrderedByRowVersion_ReturnsTheRowsChangedSince()
    {
        //Arrange
        JsonElement newest = await GetJsonAsync("api/S1Sample?$top=1&$orderby=S1SampleRowVersion desc&$select=S1SampleRowVersion");
        string watermark = newest.GetProperty("value")[0].GetProperty("S1SampleRowVersion").GetString()!;
        string[] touched = ["00000000-0000-0000-0000-000000000042", "00000000-0000-0000-0000-000000000017"];

        //Act
        foreach (string id in touched)
            Execute($"UPDATE dbo.S1Sample SET Amount = Amount WHERE S1SampleId = '{id}'");

        JsonElement changed = await GetJsonAsync(
            "api/S1Sample?$orderby=S1SampleRowVersion&$filter=" + Uri.EscapeDataString($"S1SampleRowVersion gt binary'{watermark}'"));

        //Assert
        Assert.That(Ids(changed), Is.EqualTo(touched));
    }

    /// <summary>
    /// The count is computed for the page that asks for it and is left out of the links.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithCount_ReturnsCountAndLeavesItOutOfTheNextLink()
    {
        //Arrange
        const string address = "api/S1Sample?$top=10&$count=true";

        //Act
        JsonElement page = await GetJsonAsync(address);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(page.GetProperty("@odata.count").GetInt64(), Is.EqualTo(SampleRows));
            Assert.That(Link(page, "@odata.nextLink"), Does.Not.Contain("count"));
            Assert.That(Link(page, "@syntra.previousLink"), Is.Null);
        });
    }

    /// <summary>
    /// A selection returns the selected columns only, although the key is read to continue.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_WithSelect_ReturnsOnlyTheSelectedColumns()
    {
        //Arrange
        const string address = "api/S1Sample?$top=2&$select=Name&$orderby=Amount desc";

        //Act
        JsonElement page = await GetJsonAsync(address);
        JsonElement first = page.GetProperty("value")[0];

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(first.EnumerateObject().Select(member => member.Name), Is.EqualTo(new[] { "Name" }));
            Assert.That(first.GetProperty("Name").GetString(), Is.EqualTo("Item 250"));
            Assert.That(Link(page, "@odata.nextLink"), Is.Not.Null);
        });
    }

    /// <summary>
    /// One row is addressed by its key, in parentheses or as a segment.
    /// </summary>
    /// <param name="address">The address of the row.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("api/S1Sample('00000000-0000-0000-0000-000000000007')")]
    [TestCase("api/S1Sample/00000000-0000-0000-0000-000000000007")]
    [TestCase("api/S1Sample(S1SampleId='00000000-0000-0000-0000-000000000007')")]
    public async Task Get_ByKey_ReturnsTheRow(string address)
    {
        //Arrange
        const string expectedName = "Item 007";

        //Act
        JsonElement row = await GetJsonAsync(address);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(row.GetProperty("Name").GetString(), Is.EqualTo(expectedName));
            Assert.That(row.GetProperty("Amount").GetDecimal(), Is.EqualTo(10.5m));
            Assert.That(row.GetProperty("@odata.context").GetString(), Does.EndWith("$metadata#S1Sample/$entity"));
        });
    }

    /// <summary>
    /// A key no row has is answered as not found.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_ByUnknownKey_ReturnsNotFound()
    {
        //Arrange
        const string address = "api/S1Sample('missing')";

        //Act
        using HttpResponseMessage response = await _client.GetAsync(address);

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    /// <summary>
    /// A view without a key is paged by position, in an ordering over all its columns.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_KeylessView_PagesByPosition()
    {
        //Arrange
        List<string?> categories = new List<string?>();

        //Act
        string? link = "api/VW_S1SampleSummary?$top=1";

        while (link is not null)
        {
            JsonElement page = await GetJsonAsync(link);

            foreach (JsonElement row in page.GetProperty("value").EnumerateArray())
                categories.Add(row.GetProperty("Category").GetString());

            link = Link(page, "@odata.nextLink");
        }

        //Assert
        Assert.That(categories, Is.EqualTo(new[] { null, "A", "B", "C" }));
    }

    /// <summary>
    /// A table-valued function is read with its arguments, and a column whose name is a path is
    /// written as a nested object.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_Function_PassesArgumentsAndNestsContentColumns()
    {
        //Arrange
        List<string> expected = Query<string>(
            "SELECT S1SampleId FROM dbo.S1Sample WHERE Category = 'B' AND Amount >= 300 ORDER BY S1SampleId");

        //Act
        JsonElement page = await GetJsonAsync("api/FN_S1Sample_ByCategory(Category='B',MinAmount=300)?$top=500");
        JsonElement first = page.GetProperty("value")[0];

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Ids(page), Is.EqualTo(expected));
            Assert.That(first.GetProperty("Link").GetProperty("Open").GetProperty(".Method").GetString(), Is.EqualTo("GET"));
            Assert.That(
                first.GetProperty("Link").GetProperty("Open").GetProperty(".Parameter").GetProperty("@S1SampleId").GetString(),
                Is.EqualTo(first.GetProperty("S1SampleId").GetString()));
            Assert.That(first.GetProperty("Odd_Name").GetString(), Does.StartWith("Item"));
        });
    }

    /// <summary>
    /// An argument a request leaves out takes the default the function declares.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_FunctionWithoutArguments_UsesTheDeclaredDefaults()
    {
        //Arrange
        List<string> expected = Query<string>("SELECT S1SampleId FROM dbo.S1Sample WHERE Category = 'A' ORDER BY S1SampleId");

        //Act
        JsonElement page = await GetJsonAsync("api/FN_S1Sample_ByCategory?$top=500");
        JsonElement aliased = await GetJsonAsync("api/FN_S1Sample_ByCategory?$top=500&@Category='A'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Ids(page), Is.EqualTo(expected));
            Assert.That(Ids(aliased), Is.EqualTo(expected));
        });
    }

    /// <summary>
    /// A request that cannot be served is refused with the status that says why.
    /// </summary>
    /// <param name="address">The address of the request.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("api/S1Sample?$apply=distinct", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Nope eq 1", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$top=100000", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$skiptoken=garbage", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$orderby=Name&$skiptoken=eyJkIjoibiIsIm8iOiJYIiwiayI6WyJhIl19", HttpStatusCode.BadRequest)]
    [TestCase("api/FN_S1Sample_ByCategory(Nope=1)", HttpStatusCode.BadRequest)]
    [TestCase("api/FN_S1Sample_ByCategory?@Nope=1", HttpStatusCode.BadRequest)]
    [TestCase("api/FN_S1Sample_ByCategory(MinAmount='abc')", HttpStatusCode.BadRequest)]
    [TestCase("api/VW_S1SampleSummary('A')", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample('00000000-0000-0000-0000-000000000007XYZ')", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Category eq 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Category in ('A','ABCDEFGHIJKLMNOPQRSTUVWXYZ')", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Amount ge 100.004", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Amount lt 12345678901", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=Created ge 2026-01-01T00:00:00.0001Z", HttpStatusCode.BadRequest)]
    [TestCase("api/S1Sample?$filter=S1SampleRowVersion gt binary'AAAA'", HttpStatusCode.BadRequest)]
    [TestCase("api/FN_S1Sample_ByCategory(Category='ABCDEFGHIJKLMNOPQRSTUVWXYZ')", HttpStatusCode.BadRequest)]
    [TestCase("api/DoesNotExist", HttpStatusCode.NotFound)]
    [TestCase("api/sys.objects", HttpStatusCode.NotFound)]
    [TestCase("api/FN_S1Sample_Slow", HttpStatusCode.NotFound)]
    [TestCase("api/SP_S1Sample_CREATE", HttpStatusCode.MethodNotAllowed)]
    public async Task Get_InvalidRequest_IsRefused(string address, HttpStatusCode expected)
    {
        //Arrange
        using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, address);

        //Act
        using HttpResponseMessage response = await _client.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(expected), body);
            Assert.That(JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("code").GetString(), Is.Not.Empty);
        });
    }

    /// <summary>
    /// A read never executes a stored procedure, and the answer names the method that does.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_Procedure_IsRefusedAndNamesTheMethod()
    {
        //Arrange
        const string address = "api/SP_S1Sample_UPDATE";

        //Act
        using HttpResponseMessage response = await _client.GetAsync(address);

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
            Assert.That(response.Content.Headers.Allow, Is.EqualTo(new[] { "PATCH" }));
        });
    }

    /// <summary>
    /// A procedure is executed with typed parameters and answers with its rows, its output
    /// parameters and its return value.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Post_CreateProcedure_ReturnsRowsOutputAndReturnValue()
    {
        //Arrange
        string id = Guid.NewGuid().ToString();
        string body = JsonSerializer.Serialize(new { S1SampleId = id, Name = "Créé – ✓", Amount = 12.34m });

        //Act
        using HttpResponseMessage response = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE", body);
        JsonElement result = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        string? stored = Query<string>($"SELECT Name FROM dbo.S1Sample WHERE S1SampleId = '{id}'").SingleOrDefault();
        Execute($"DELETE FROM dbo.S1Sample WHERE S1SampleId = '{id}'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(result.GetProperty("value")[0].GetProperty("Name").GetString(), Is.EqualTo("Créé – ✓"));
            Assert.That(result.GetProperty("@syntra.output").GetProperty("Total").GetInt32(), Is.EqualTo(SampleRows + 1));
            Assert.That(result.GetProperty("@syntra.returnValue").GetInt32(), Is.EqualTo(7));
            Assert.That(stored, Is.EqualTo("Créé – ✓"));
        });
    }

    /// <summary>
    /// A procedure answers only to its own method, and an error it raises sets the status.
    /// </summary>
    /// <param name="method">The method of the request.</param>
    /// <param name="address">The address of the request.</param>
    /// <param name="body">The body of the request.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("POST", "api/SP_S1Sample_UPDATE", "{}", HttpStatusCode.MethodNotAllowed)]
    [TestCase("PATCH", "api/SP_S1Sample_UPDATE", """{"S1SampleId":"missing","Name":"x"}""", HttpStatusCode.NotFound)]
    [TestCase("PATCH", "api/SP_S1Sample_UPDATE", """{"S1SampleId":"x","Nope":1}""", HttpStatusCode.BadRequest)]
    [TestCase("PATCH", "api/SP_S1Sample_UPDATE", """{"S1SampleId":"x"}""", HttpStatusCode.BadRequest)]
    [TestCase("PATCH", "api/SP_S1Sample_UPDATE", "[1]", HttpStatusCode.BadRequest)]
    [TestCase("PATCH", "api/SP_S1Sample_Fail_UPDATE", "{}", HttpStatusCode.Conflict)]
    [TestCase("PUT", "api/SP_S1Sample_Declared", "{}", HttpStatusCode.OK)]
    [TestCase("POST", "api/SP_S1Sample_Declared", "{}", HttpStatusCode.MethodNotAllowed)]
    [TestCase("POST", "api/S1Sample", "{}", HttpStatusCode.MethodNotAllowed)]
    [TestCase("DELETE", "api/SP_S1Sample_DELETE?@S1SampleId='missing'", "", HttpStatusCode.OK)]
    public async Task Send_Procedure_AnswersWithTheExpectedStatus(string method, string address, string body, HttpStatusCode expected)
    {
        //Arrange
        HttpMethod httpMethod = new HttpMethod(method);

        //Act
        using HttpResponseMessage response = await SendAsync(httpMethod, address, body);
        string content = await response.Content.ReadAsStringAsync();

        //Assert
        Assert.That(response.StatusCode, Is.EqualTo(expected), content);
    }

    /// <summary>
    /// The message of an error a procedure raises reaches the caller, also when the procedure
    /// had already returned a result.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Patch_ProcedureRaisingAfterAResult_ReturnsTheErrorNotTheResult()
    {
        //Arrange
        const string address = "api/SP_S1Sample_Fail_UPDATE";

        //Act
        using HttpResponseMessage response = await SendAsync(HttpMethod.Patch, address, "{}");
        JsonElement error = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("error");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            Assert.That(error.GetProperty("message").GetString(), Is.EqualTo("Raised after a result."));
        });
    }

    /// <summary>
    /// The entity data model lists keyed objects as entity sets, the others as functions and
    /// procedures as actions with their method.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_Metadata_DescribesEveryKindOfObject()
    {
        //Arrange
        XNamespace edm = "http://docs.oasis-open.org/odata/ns/edm";

        //Act
        using HttpResponseMessage response = await _client.GetAsync("api/$metadata");
        XDocument document = XDocument.Parse(await response.Content.ReadAsStringAsync());
        using HttpRequestMessage conditional = new HttpRequestMessage(HttpMethod.Get, "api/$metadata");
        conditional.Headers.TryAddWithoutValidation("If-None-Match", response.Headers.ETag?.Tag);
        using HttpResponseMessage unchanged = await _client.SendAsync(conditional);

        List<string> entitySets = Names(document, edm + "EntitySet");
        List<string> functions = Names(document, edm + "FunctionImport");
        List<string> actions = Names(document, edm + "ActionImport");
        XElement update = document.Descendants(edm + "Action").Single(action => (string?)action.Attribute("Name") == "SP_S1Sample_UPDATE");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(entitySets, Is.SupersetOf(new[] { "S1Sample", "VA_S1Sample" }));
            Assert.That(functions, Is.SupersetOf(new[] { "VW_S1SampleSummary", "FN_S1Sample_ByCategory" }));
            Assert.That(functions, Has.No.Member("FN_S1Sample_Slow"));
            Assert.That(actions, Is.SupersetOf(new[] { "SP_S1Sample_CREATE", "SP_S1Sample_UPDATE", "SP_S1Sample_DELETE" }));
            Assert.That(update.Descendants(edm + "Annotation").Select(annotation => (string?)annotation.Attribute("String")), Has.Member("PATCH"));
            Assert.That(unchanged.StatusCode, Is.EqualTo(HttpStatusCode.NotModified));
        });
    }

    /// <summary>
    /// The OpenAPI description lists a procedure under the method it answers to.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_OpenApi_ListsProceduresUnderTheirMethod()
    {
        //Arrange
        const string address = "api/openapi.json";

        //Act
        JsonElement document = await GetJsonAsync(address);
        JsonElement paths = document.GetProperty("paths");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(document.GetProperty("openapi").GetString(), Does.StartWith("3.0"));
            Assert.That(paths.GetProperty("/S1Sample").EnumerateObject().Select(member => member.Name), Has.Member("get").And.No.Member("post"));
            Assert.That(paths.GetProperty("/S1Sample/{S1SampleId}").EnumerateObject().Select(member => member.Name), Has.No.Member("patch").And.No.Member("delete"));
            Assert.That(paths.EnumerateObject().Select(path => path.Name), Has.None.Contains("$count"));
            Assert.That(document.GetRawText(), Does.Not.Contain("$expand").And.Not.Contain("$search"));
            Assert.That(paths.GetProperty("/SP_S1Sample_CREATE").TryGetProperty("post", out _), Is.True);
            Assert.That(paths.GetProperty("/SP_S1Sample_UPDATE").TryGetProperty("patch", out _), Is.True);
            Assert.That(paths.GetProperty("/SP_S1Sample_UPDATE").TryGetProperty("post", out _), Is.False);
            Assert.That(paths.GetProperty("/SP_S1Sample_Declared").TryGetProperty("put", out _), Is.True);
        });
    }

    /// <summary>
    /// The OpenAPI description is one document in two formats: <c>api/openapi</c> writes the
    /// format the <c>Accept</c> header names and varies by it, <c>api/openapi.json</c> and
    /// <c>api/openapi.yaml</c> write the format of their extension, and the two ways give the
    /// same bytes.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_OpenApi_ServesJsonAndYamlByHeaderAndByExtension()
    {
        //Arrange
        using HttpRequestMessage asJson = new HttpRequestMessage(HttpMethod.Get, "api/openapi");
        asJson.Headers.Accept.ParseAdd("application/json");
        using HttpRequestMessage asYaml = new HttpRequestMessage(HttpMethod.Get, "api/openapi");
        asYaml.Headers.Accept.ParseAdd("application/yaml");
        using HttpRequestMessage asXml = new HttpRequestMessage(HttpMethod.Get, "api/openapi");
        asXml.Headers.Accept.ParseAdd("application/xml");

        //Act
        using HttpResponseMessage jsonByHeader = await _client.SendAsync(asJson);
        using HttpResponseMessage yamlByHeader = await _client.SendAsync(asYaml);
        using HttpResponseMessage refused = await _client.SendAsync(asXml);
        using HttpResponseMessage jsonByFile = await _client.GetAsync("api/openapi.json");
        using HttpResponseMessage yamlByFile = await _client.GetAsync("api/openapi.yaml");
        using HttpResponseMessage unknown = await _client.GetAsync("api/openapi.xml");
        string yaml = await yamlByFile.Content.ReadAsStringAsync();
        string jsonByHeaderBody = await jsonByHeader.Content.ReadAsStringAsync();
        string jsonByFileBody = await jsonByFile.Content.ReadAsStringAsync();
        string yamlByHeaderBody = await yamlByHeader.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(jsonByHeader.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(jsonByHeader.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/json"));
            Assert.That(jsonByHeader.Headers.Vary, Has.Member("Accept"));
            Assert.That(jsonByHeaderBody, Is.EqualTo(jsonByFileBody));
            Assert.That(yamlByHeader.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(yamlByHeader.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/yaml"));
            Assert.That(yamlByHeaderBody, Is.EqualTo(yaml));
            Assert.That(yamlByFile.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/yaml"));
            Assert.That(yaml, Does.StartWith("openapi: 3.0"));
            Assert.That(yaml, Does.Contain("/SP_S1Sample_UPDATE:").And.Contain("patch:"));
            Assert.That(jsonByFile.Headers.Vary, Is.Empty);
            Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.NotAcceptable));
            Assert.That(unknown.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        });
    }

    /// <summary>
    /// The service document and the description of one object state kind, method, key, columns
    /// and parameters.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_Descriptions_StateKindMethodKeyAndMembers()
    {
        //Arrange
        const string function = "FN_S1Sample_ByCategory";

        //Act
        JsonElement service = await GetJsonAsync("api");
        JsonElement described = await GetJsonAsync("api/$metadata/" + function);
        JsonElement procedure = await GetJsonAsync("api/$metadata/SP_S1Sample_CREATE");
        JsonElement table = await GetJsonAsync("api/$metadata/S1Sample");

        Dictionary<string, string?> kinds = service.GetProperty("value").EnumerateArray()
            .ToDictionary(item => item.GetProperty("name").GetString()!, item => item.GetProperty("kind").GetString());

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(kinds["S1Sample"], Is.EqualTo("EntitySet"));
            Assert.That(kinds.Keys, Has.No.Member("FN_S1Sample_Slow"));
            Assert.That(kinds["VW_S1SampleSummary"], Is.EqualTo("FunctionImport"));
            Assert.That(kinds["SP_S1Sample_CREATE"], Is.EqualTo("ActionImport"));
            Assert.That(described.GetProperty("kind").GetString(), Is.EqualTo("InlineFunction"));
            Assert.That(described.GetProperty("key")[0].GetString(), Is.EqualTo("S1SampleId"));
            Assert.That(described.GetProperty("parameters")[1].GetProperty("type").GetString(), Is.EqualTo("decimal"));
            Assert.That(procedure.GetProperty("method").GetString(), Is.EqualTo("POST"));
            Assert.That(procedure.GetProperty("parameters")[3].GetProperty("output").GetBoolean(), Is.True);
            Assert.That(table.GetProperty("description").GetString(), Is.EqualTo("Sample rows."));
            Assert.That(table.GetProperty("columns")[1].GetProperty("maxLength").GetInt32(), Is.EqualTo(100));
        });
    }

    /// <summary>
    /// Every session belongs to the caller, also when many requests share a small pool.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_ConcurrentRequests_AllRunAsTheCaller()
    {
        //Arrange
        string expected = OperatingSystem.IsWindows() ? WindowsIdentity.GetCurrent().Name : string.Empty;

        //Act
        JsonElement[] pages = await Task.WhenAll(Enumerable.Range(0, 40).Select(_ => GetJsonAsync("api/VW_S1Session")));
        List<string?> logins = pages.Select(page => page.GetProperty("value")[0].GetProperty("Login").GetString()).ToList();
        List<string?> programs = pages.Select(page => page.GetProperty("value")[0].GetProperty("Program").GetString()).ToList();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(logins, Is.All.EqualTo(expected).IgnoreCase);
            Assert.That(programs, Is.All.EqualTo("Syntra.Api"));
        });
    }

    /// <summary>
    /// A procedure that fails with a transaction open and a session value set leaves neither
    /// behind for the requests that reuse its connection, and its change is not kept.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Patch_ProcedureFailingInsideATransaction_LeavesNoSessionStateBehind()
    {
        //Arrange
        const string address = "api/SP_S1Session_Leak_UPDATE";

        //Act
        HttpStatusCode[] failures = await Task.WhenAll(Enumerable.Range(0, 8).Select(async _ =>
        {
            using HttpResponseMessage response = await SendAsync(HttpMethod.Patch, address, "{}");
            return response.StatusCode;
        }));
        JsonElement[] pages = await Task.WhenAll(Enumerable.Range(0, 24).Select(_ => GetJsonAsync("api/VW_S1Session")));
        List<JsonElement> sessions = pages.Select(page => page.GetProperty("value")[0]).ToList();
        string? name = Query<string>("SELECT Name FROM dbo.S1Sample WHERE S1SampleId = '00000000-0000-0000-0000-000000000001'").Single();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(failures, Is.All.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(sessions.Select(session => session.GetProperty("Leak").ValueKind), Is.All.EqualTo(JsonValueKind.Null));
            Assert.That(sessions.Select(session => session.GetProperty("OpenTransactions").GetInt32()), Is.All.EqualTo(0));
            Assert.That(name, Is.EqualTo("Item 001"));
        });
    }

    /// <summary>
    /// A caller that walks away in the middle of a large page does not disturb the requests
    /// that follow on the same pool.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_CancelledWhileReading_LeavesThePoolUsable()
    {
        //Arrange
        string expected = OperatingSystem.IsWindows() ? WindowsIdentity.GetCurrent().Name : string.Empty;
        int abandoned = 0;

        //Act
        for (int attempt = 0; attempt < 6; attempt++)
        {
            using CancellationTokenSource cancellation = new CancellationTokenSource();
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "api/VW_S1Large?$top=1500");

            try
            {
                using HttpResponseMessage response = await _client.SendAsync(
                    request, HttpCompletionOption.ResponseHeadersRead, cancellation.Token);
                await using Stream stream = await response.Content.ReadAsStreamAsync(cancellation.Token);
                byte[] buffer = new byte[4096];
                await stream.ReadExactlyAsync(buffer, cancellation.Token);
                cancellation.Cancel();
                await stream.ReadExactlyAsync(buffer, cancellation.Token);
            }
            catch (Exception exception) when (exception is OperationCanceledException or IOException or HttpRequestException)
            {
                abandoned++;
            }
        }

        JsonElement[] pages = await Task.WhenAll(Enumerable.Range(0, 16).Select(_ => GetJsonAsync("api/VW_S1Session")));
        JsonElement complete = await GetJsonAsync("api/VW_S1Large?$top=3&$select=Id");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(abandoned, Is.EqualTo(6));
            Assert.That(pages.Select(page => page.GetProperty("value")[0].GetProperty("Login").GetString()), Is.All.EqualTo(expected).IgnoreCase);
            Assert.That(complete.GetProperty("value").EnumerateArray().Select(row => row.GetProperty("Id").GetInt64()), Is.EqualTo(new long[] { 1, 2, 3 }));
        });
    }

    /// <summary>
    /// A read that fails after rows were written is never answered as a complete page.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_FailingWhileReading_IsNotAnsweredAsACompletePage()
    {
        //Arrange
        bool complete;

        //Act
        try
        {
            using HttpResponseMessage response = await _client.GetAsync("api/VW_S1Broken?$top=1000");
            string body = await response.Content.ReadAsStringAsync();
            using JsonDocument document = JsonDocument.Parse(body);
            complete = response.IsSuccessStatusCode && document.RootElement.TryGetProperty("value", out _);
        }
        catch (Exception exception) when (exception is IOException or HttpRequestException or JsonException or OperationCanceledException)
        {
            complete = false;
        }

        JsonElement healthy = await GetJsonAsync("api/VW_S1Broken?$top=5&$filter=S1BrokenId lt '00000000-0000-0000-0000-000000000100'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(complete, Is.False);
            Assert.That(healthy.GetProperty("value").GetArrayLength(), Is.EqualTo(5));
        });
    }

    /// <summary>
    /// An error of the database is answered with the status and the code of its kind and a
    /// message that names nothing of the database, and the log holds the error of the database
    /// under the trace identifier the caller received.
    /// </summary>
    /// <param name="kind">Which error the procedure causes.</param>
    /// <param name="expectedStatus">The expected status.</param>
    /// <param name="expectedCode">The expected code.</param>
    /// <param name="number">The number of the error of the database.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("duplicate", 409, "Duplicate", 2627)]
    [TestCase("required", 400, "ValueRequired", 515)]
    [TestCase("toolong", 400, "ValueTooLong", 2628)]
    [TestCase("constraint", 409, "ConstraintViolation", 547)]
    [TestCase("convert", 400, "InvalidValue", 245)]
    [TestCase("range", 400, "ValueOutOfRange", 8115)]
    [TestCase("divide", 500, "ServerError", 8134)]
    [TestCase("severe", 500, "ServerError", 50000)]
    public async Task Patch_ProcedureFailingInTheDatabase_AnswersForTheCallerAndLogsTheCause(
        string kind, int expectedStatus, string expectedCode, int number)
    {
        //Arrange
        string[] internals = ["S1Sample", "dbo.", "PRIMARY KEY", "PK__", "INSERT", "CHECK", "Divide", "Secret", "SqlException"];
        string body = JsonSerializer.Serialize(new { Kind = kind });

        //Act
        using HttpResponseMessage response = await SendAsync(HttpMethod.Patch, "api/SP_S1Error_UPDATE", body);
        string content = await response.Content.ReadAsStringAsync();
        JsonElement error = JsonDocument.Parse(content).RootElement.GetProperty("error");
        string traceId = error.GetProperty("innererror").GetProperty("traceId").GetString()!;
        string? logged = _factory!.Log.Entries.FirstOrDefault(entry => entry.Contains(traceId, StringComparison.Ordinal));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(expectedStatus), content);
            Assert.That(error.GetProperty("code").GetString(), Is.EqualTo(expectedCode));
            Assert.That(error.GetProperty("message").GetString(), Is.Not.Empty);
            Assert.That(internals.Where(word => content.Contains(word, StringComparison.OrdinalIgnoreCase)), Is.Empty);
            Assert.That(traceId, Is.Not.Empty);
            Assert.That(logged, Does.Contain($"Database error {number},"));
            Assert.That(logged, Does.StartWith(expectedStatus >= 500 ? "Error" : "Information"));
        });
    }

    /// <summary>
    /// The message of an error a procedure raises on purpose reaches the caller, and only that
    /// message: the text of an error of the database that follows it stays in the log.
    /// </summary>
    /// <param name="kind">Which error the procedure causes.</param>
    /// <param name="expectedStatus">The expected status.</param>
    /// <param name="expectedMessage">The expected message.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("business", 422, "The amount has to be positive.")]
    [TestCase("mixed", 400, "The request cannot be decided twice.")]
    public async Task Patch_ProcedureRaisingItsOwnError_ReturnsOnlyItsOwnMessage(string kind, int expectedStatus, string expectedMessage)
    {
        //Arrange
        string body = JsonSerializer.Serialize(new { Kind = kind });

        //Act
        using HttpResponseMessage response = await SendAsync(HttpMethod.Patch, "api/SP_S1Error_UPDATE", body);
        string content = await response.Content.ReadAsStringAsync();
        JsonElement error = JsonDocument.Parse(content).RootElement.GetProperty("error");
        string traceId = error.GetProperty("innererror").GetProperty("traceId").GetString()!;
        string? logged = _factory!.Log.Entries.FirstOrDefault(entry => entry.Contains(traceId, StringComparison.Ordinal));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(expectedStatus), content);
            Assert.That(error.GetProperty("code").GetString(), Is.EqualTo("DatabaseError"));
            Assert.That(error.GetProperty("message").GetString(), Is.EqualTo(expectedMessage));
            Assert.That(logged, Does.Contain(expectedMessage));

            if (kind == "mixed")
                Assert.That(logged, Does.Contain("[2627]"));
        });
    }

    /// <summary>
    /// A value that fits the column it is compared with selects exactly the rows the database
    /// selects for it; the boundary of a decimal and of a point in time is not moved.
    /// </summary>
    /// <param name="filter">The filter of the request.</param>
    /// <param name="where">The same condition in SQL.</param>
    /// <returns>A task that completes when the test has finished.</returns>
    [TestCase("Amount ge 100.00", "Amount >= 100.00")]
    [TestCase("Amount gt 99.99", "Amount > 99.99")]
    [TestCase("Amount eq 100.5", "Amount = 100.5")]
    [TestCase("Created ge 2026-01-01T01:00:00.000Z", "Created >= '2026-01-01T01:00:00.000'")]
    [TestCase("Category eq 'A'", "Category = 'A'")]
    public async Task Get_FilterValueThatFits_SelectsTheRowsTheDatabaseSelects(string filter, string where)
    {
        //Arrange
        List<string> expected = Query<string>($"SELECT S1SampleId FROM dbo.S1Sample WHERE {where} ORDER BY S1SampleId");

        //Act
        JsonElement page = await GetJsonAsync("api/S1Sample?$top=1500&$select=S1SampleId&$filter=" + Uri.EscapeDataString(filter));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(expected, Is.Not.Empty);
            Assert.That(Ids(page), Is.EqualTo(expected));
        });
    }

    /// <summary>
    /// A value that does not fit the column it is compared with is refused with the reason,
    /// instead of being cut to the column and selecting rows the caller did not ask for.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_KeyLongerThanTheColumn_IsRefusedWithTheReason()
    {
        //Arrange
        const string address = "api/S1Sample('00000000-0000-0000-0000-000000000007XYZ')";

        //Act
        using HttpResponseMessage response = await _client.GetAsync(address);
        string message = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement
            .GetProperty("error").GetProperty("message").GetString()!;

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(message, Does.Contain("S1SampleId").And.Contain("39 characters").And.Contain("varchar(36)"));
        });
    }

    /// <summary>
    /// Text longer than the parameter of a procedure is refused and nothing is stored, instead
    /// of being stored cut; a number with more decimal places than the parameter holds is
    /// rounded, as the database itself rounds it.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Post_ValueBeyondTheParameter_RefusesLongTextAndRoundsDecimals()
    {
        //Arrange
        string refusedId = Guid.NewGuid().ToString();
        string roundedId = Guid.NewGuid().ToString();
        string tooLong = JsonSerializer.Serialize(new { S1SampleId = refusedId, Name = new string('n', 101) });
        string rounded = JsonSerializer.Serialize(new { S1SampleId = roundedId, Name = "Rounded", Amount = 12.345m });

        //Act
        using HttpResponseMessage refused = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE", tooLong);
        string refusal = await refused.Content.ReadAsStringAsync();
        using HttpResponseMessage accepted = await SendAsync(HttpMethod.Post, "api/SP_S1Sample_CREATE", rounded);
        int stored = Query<int>($"SELECT COUNT(*) FROM dbo.S1Sample WHERE S1SampleId = '{refusedId}'").Single();
        decimal amount = Query<decimal>($"SELECT Amount FROM dbo.S1Sample WHERE S1SampleId = '{roundedId}'").Single();
        Execute($"DELETE FROM dbo.S1Sample WHERE S1SampleId = '{roundedId}'");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(refused.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), refusal);
            Assert.That(refusal, Does.Contain("101 characters").And.Contain("nvarchar(100)"));
            Assert.That(stored, Is.Zero);
            Assert.That(accepted.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(amount, Is.EqualTo(12.35m).Or.EqualTo(12.34m));
        });
    }

    /// <summary>
    /// A read of changes does not pass a change that is not committed yet. While a transaction
    /// that changed one row is open, a change committed after it is held back, so the highest
    /// row version the caller has seen stays below the open change; once the transaction is
    /// committed, both changes are returned. The database reads from row versions (read
    /// committed snapshot), where the open change would otherwise be skipped for good.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_DeltaWhileATransactionIsOpen_NeverLosesTheUncommittedChange()
    {
        //Arrange
        string database = "SyntraApiDeltaTests_" + Guid.NewGuid().ToString("N");
        string connectionString = ServerConnectionString + ";Database=" + database;

        using (SqlConnection server = new SqlConnection(ServerConnectionString))
        {
            server.Open();
            Execute(server, $"CREATE DATABASE [{database}]; ALTER DATABASE [{database}] SET READ_COMMITTED_SNAPSHOT ON;");
        }

        try
        {
            using (SqlConnection setup = new SqlConnection(connectionString))
            {
                setup.Open();
                Execute(setup, "CREATE TABLE dbo.S1Sample (S1SampleId VARCHAR(36) NOT NULL PRIMARY KEY, Name NVARCHAR(100) NOT NULL, S1SampleRowVersion ROWVERSION NOT NULL);");
                Execute(setup, "INSERT INTO dbo.S1Sample (S1SampleId, Name) VALUES ('first', N'1'), ('second', N'2'), ('third', N'3');");
            }

            using ApiFactory factory = new ApiFactory(
                @"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Database=" + database);
            using HttpClient client = factory.CreateClient();
            const string newest = "api/S1Sample?$top=1&$orderby=S1SampleRowVersion desc&$select=S1SampleId,S1SampleRowVersion";
            string mark = (await ReadAsync(client, newest)).GetProperty("value")[0].GetProperty("S1SampleRowVersion").GetString()!;
            List<string> seen = new List<string>();
            List<string> whileOpen;

            //Act
            using (SqlConnection open = new SqlConnection(connectionString))
            using (SqlConnection other = new SqlConnection(connectionString))
            {
                open.Open();
                other.Open();

                using SqlTransaction transaction = open.BeginTransaction();
                using (SqlCommand uncommitted = new SqlCommand("UPDATE dbo.S1Sample SET Name = N'open' WHERE S1SampleId = 'first';", open, transaction))
                    uncommitted.ExecuteNonQuery();

                Execute(other, "UPDATE dbo.S1Sample SET Name = N'committed' WHERE S1SampleId = 'second';");

                JsonElement during = await ReadAsync(client, Delta(mark));
                whileOpen = Ids(during);
                seen.AddRange(whileOpen);

                if (during.GetProperty("value").GetArrayLength() > 0)
                    mark = during.GetProperty("value").EnumerateArray().Last().GetProperty("S1SampleRowVersion").GetString()!;

                transaction.Commit();
            }

            JsonElement after = await ReadAsync(client, Delta(mark));
            seen.AddRange(Ids(after));

            //Assert
            Assert.Multiple(() =>
            {
                Assert.That(whileOpen, Is.Empty);
                Assert.That(seen, Is.EqualTo(new[] { "first", "second" }));
            });
        }
        finally
        {
            SqlConnection.ClearAllPools();

            using SqlConnection server = new SqlConnection(ServerConnectionString);
            server.Open();
            Execute(server, $"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}];");
        }

        static string Delta(string from)
        {
            return "api/S1Sample?$orderby=S1SampleRowVersion&$select=S1SampleId,S1SampleRowVersion&$filter="
                + Uri.EscapeDataString($"S1SampleRowVersion gt binary'{from}'");
        }

        static async Task<JsonElement> ReadAsync(HttpClient client, string address)
        {
            using HttpResponseMessage response = await client.GetAsync(address);
            string body = await response.Content.ReadAsStringAsync();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);
            return JsonDocument.Parse(body).RootElement.Clone();
        }
    }

    /// <summary>
    /// An address nothing answers to is refused in the format of every other failure.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Get_AddressOutsideTheApi_IsNotFoundWithAnErrorObject()
    {
        //Arrange
        const string address = "nothing/here";

        //Act
        using HttpResponseMessage response = await _client.GetAsync(address);
        string content = await response.Content.ReadAsStringAsync();

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(JsonDocument.Parse(content).RootElement.GetProperty("error").GetProperty("code").GetString(), Is.EqualTo("NotFound"));
        });
    }

    /// <summary>
    /// A failure is written to the log file of the configured folder, with the trace identifier
    /// the caller received and the error of the database.
    /// </summary>
    /// <returns>A task that completes when the test has finished.</returns>
    [Test]
    public async Task Patch_ProcedureFailing_IsWrittenToTheLogFile()
    {
        //Arrange
        string folder = Path.Combine(Path.GetTempPath(), "SyntraApiLog_" + Guid.NewGuid().ToString("N"));
        string traceId;

        try
        {
            //Act
            using (ApiFactory factory = new ApiFactory(
                @"Server=(localdb)\MSSQLLocalDB;Connect Timeout=60;Encrypt=false;Database=" + _databaseName, folder))
            using (HttpClient client = factory.CreateClient())
            {
                using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Patch, "api/SP_S1Error_UPDATE")
                {
                    Content = new StringContent("""{"Kind":"divide"}""", Encoding.UTF8, "application/json")
                };
                using HttpResponseMessage response = await client.SendAsync(request);
                traceId = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement
                    .GetProperty("error").GetProperty("innererror").GetProperty("traceId").GetString()!;
            }

            string written = await ReadClosedLogAsync(folder);

            //Assert
            Assert.Multiple(() =>
            {
                Assert.That(written, Does.Contain(traceId));
                Assert.That(written, Does.Contain("Database error 8134,"));
                Assert.That(written, Does.Contain("Divide by zero"));
            });
        }
        finally
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }
    }

    /// <summary>
    /// Reads the log files of a folder once the hosted API that wrote them has closed them,
    /// which it does shortly after it is disposed.
    /// </summary>
    /// <param name="folder">The folder.</param>
    /// <returns>The text of the files.</returns>
    /// <exception cref="IOException">The files were not closed within ten seconds.</exception>
    private static async Task<string> ReadClosedLogAsync(string folder)
    {
        DateTime deadline = DateTime.UtcNow.AddSeconds(10);

        while (true)
        {
            try
            {
                return string.Concat(Directory.GetFiles(folder).Select(File.ReadAllText));
            }
            catch (IOException) when (DateTime.UtcNow < deadline)
            {
                await Task.Delay(100);
            }
        }
    }

    /// <summary>
    /// Sends a request with a JSON body.
    /// </summary>
    /// <param name="method">The method.</param>
    /// <param name="address">The address.</param>
    /// <param name="body">The body; empty for none.</param>
    /// <returns>The response.</returns>
    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string address, string body)
    {
        using HttpRequestMessage request = new HttpRequestMessage(method, address);

        if (body.Length > 0)
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        return await _client.SendAsync(request);
    }

    /// <summary>
    /// Reads an address and parses the JSON it answers with.
    /// </summary>
    /// <param name="address">The address, relative or absolute.</param>
    /// <returns>The root of the document.</returns>
    private async Task<JsonElement> GetJsonAsync(string address)
    {
        using HttpResponseMessage response = await _client.GetAsync(address);
        string body = await response.Content.ReadAsStringAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), body);

        return JsonDocument.Parse(body).RootElement.Clone();
    }

    /// <summary>
    /// Reads the identifiers of the rows of a page.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The identifiers, in order.</returns>
    private static List<string> Ids(JsonElement page)
    {
        return page.GetProperty("value").EnumerateArray()
            .Select(row => row.GetProperty("S1SampleId").GetString()!)
            .ToList();
    }

    /// <summary>
    /// Reads a link of a page.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="name">Name of the link.</param>
    /// <returns>The link, or <c>null</c> when the page carries none of that name.</returns>
    private static string? Link(JsonElement page, string name)
    {
        return page.TryGetProperty(name, out JsonElement link) ? link.GetString() : null;
    }

    /// <summary>
    /// Reads the names of the elements of one kind in a model.
    /// </summary>
    /// <param name="document">The model.</param>
    /// <param name="element">The kind of element.</param>
    /// <returns>The names.</returns>
    private static List<string> Names(XDocument document, XName element)
    {
        return document.Descendants(element).Select(item => (string)item.Attribute("Name")!).ToList();
    }

    /// <summary>
    /// Reads the first column of a query against the fixture database.
    /// </summary>
    /// <typeparam name="T">Type of the column.</typeparam>
    /// <param name="sql">The query.</param>
    /// <returns>The values, in order.</returns>
    private List<T> Query<T>(string sql)
    {
        using SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName);
        connection.Open();
        using SqlCommand command = new SqlCommand(sql, connection);
        using SqlDataReader reader = command.ExecuteReader();
        List<T> result = new List<T>();

        while (reader.Read())
            result.Add(reader.GetFieldValue<T>(0));

        return result;
    }

    /// <summary>
    /// Executes a statement against the fixture database.
    /// </summary>
    /// <param name="sql">The statement.</param>
    private void Execute(string sql)
    {
        using SqlConnection connection = new SqlConnection(ServerConnectionString + ";Database=" + _databaseName);
        connection.Open();
        Execute(connection, sql);
    }

    /// <summary>
    /// Executes a statement on a connection.
    /// </summary>
    /// <param name="connection">The connection.</param>
    /// <param name="sql">The statement.</param>
    private static void Execute(SqlConnection connection, string sql)
    {
        using SqlCommand command = new SqlCommand(sql, connection) { CommandTimeout = 120 };
        command.ExecuteNonQuery();
    }

    #endregion
}
