using System.Data;
using System.Data.Common;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Provider.Oracle.Settings;
using PenguinConverters.Syntra.Provider.Oracle.Source;

namespace PenguinConverters.Syntra.Provider.Oracle.Tests;

[TestFixture]
public class ProviderTests
{
    #region Fields

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

    #endregion

    #region Methods

    private static Provider Build(Configuration configuration)
    {
        Provider provider = new Provider { Configuration = configuration };

        provider.SetLogger(NullLogger.Instance);

        return provider;
    }

    private static DataTable CreateTable(params (string Name, Type Type)[] columns)
    {
        DataTable table = new DataTable();

        foreach ((string name, Type type) in columns)
        {
            table.Columns.Add(name, type);
        }

        return table;
    }

    private static async Task<List<IEntity>> ReadAsync(Provider provider, DataTable table)
    {
        List<IEntity> entities = [];

        using DbDataReader reader = table.CreateDataReader();

        await foreach (IEntity entity in provider.ReadAsync(reader))
        {
            entities.Add(entity);
        }

        return entities;
    }

    private static object Deserialize(byte[] value, Type type)
    {
        return JsonSerializer.Deserialize(value, type, JsonOptions)!;
    }

    [Test]
    public async Task ReadAsync_Rows_BecomeEntitiesWithNullForDatabaseNull()
    {
        //Arrange
        using DataTable table = CreateTable(("ID", typeof(decimal)), ("EMAIL", typeof(string)));
        table.Rows.Add(1m, "ann@example.com");
        table.Rows.Add(2m, DBNull.Value);
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES" });

        //Act
        List<IEntity> entities = await ReadAsync(provider, table);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(2));
        Assert.That(entities[0]["email"], Is.EqualTo("ann@example.com"));
        Assert.That(entities[1].Properties.ContainsKey("EMAIL"), Is.True);
        Assert.That(entities[1]["EMAIL"], Is.Null);
        Assert.That(entities[1].State, Is.EqualTo(EntityState.Unclassified));
    }

    [Test]
    public async Task ReadAsync_DeletedColumn_DeliversTheRowsItMarksAsDeleted()
    {
        //Arrange
        using DataTable table = CreateTable(("ID", typeof(decimal)), ("DELETED_AT", typeof(DateTime)));
        table.Rows.Add(1m, DBNull.Value);
        table.Rows.Add(2m, new DateTime(2026, 12, 1));
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES", DeletedColumn = "DELETED_AT" });

        //Act
        List<IEntity> entities = await ReadAsync(provider, table);

        //Assert
        Assert.That(entities.Select(entity => entity.State), Is.EqualTo(new[] { EntityState.Updated, EntityState.Deleted }));
    }

    [Test]
    public async Task ReadAsync_OffsetColumn_StoresTheHighestValueAsMetadata()
    {
        //Arrange
        using DataTable table = CreateTable(("ID", typeof(decimal)), ("MODIFIED", typeof(decimal)));
        table.Rows.Add(1m, 999m);
        table.Rows.Add(2m, 1000m);
        table.Rows.Add(3m, DBNull.Value);
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED" });

        //Act
        await ReadAsync(provider, table);
        State? state = JsonSerializer.Deserialize<State>(provider.Metadata!);

        //Assert
        Assert.That(state!.OffsetColumn, Is.EqualTo("MODIFIED"));
        Assert.That(state.Offset, Is.EqualTo("1000"));
        Assert.That(state.OffsetType, Is.EqualTo("System.Decimal"));
        Assert.That(state.OracleType, Is.EqualTo("Decimal"));
    }

    [Test]
    public async Task ReadAsync_NoRowChanged_KeepsTheMetadataOfThePreviousRun()
    {
        //Arrange
        using DataTable table = CreateTable(("ID", typeof(decimal)), ("MODIFIED", typeof(decimal)));
        byte[] previous = Encoding.UTF8.GetBytes("""{"OffsetColumn":"MODIFIED","Offset":"1000","OffsetType":"System.Decimal"}""");
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED", Delta = true });
        provider.SetMetadata(previous);

        //Act
        List<IEntity> entities = await ReadAsync(provider, table);

        //Assert
        Assert.That(entities, Is.Empty);
        Assert.That(provider.Metadata, Is.SameAs(previous));
    }

    [Test]
    public async Task ReadAsync_OffsetOfAType_ThatCannotBeStored_StoresNoOffset()
    {
        //Arrange
        using DataTable table = CreateTable(("ID", typeof(decimal)), ("MODIFIED", typeof(byte[])));
        table.Rows.Add(1m, new byte[] { 1, 2 });
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES", OffsetColumn = "MODIFIED" });

        //Act
        List<IEntity> entities = await ReadAsync(provider, table);

        //Assert
        Assert.That(entities, Has.Count.EqualTo(1));
        Assert.That(provider.Metadata, Is.Null);
    }

    [Test]
    public async Task RetrieveAsync_NoConfiguration_ReportsAnError()
    {
        //Arrange
        Provider provider = new Provider();

        //Act
        await foreach (IEntity _ in provider.RetrieveAsync(["ID"]))
        {
        }

        //Assert
        Assert.That(provider.HadErrors, Is.True);
    }

    [Test]
    public async Task RetrieveAsync_NoConnectionString_Throws()
    {
        //Arrange
        Provider provider = Build(new Configuration { TableName = "HR.EMPLOYEES" });

        //Act
        Func<Task> act = async () =>
        {
            await foreach (IEntity _ in provider.RetrieveAsync(["ID"]))
            {
            }
        };

        //Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => act());
    }

    [Test]
    public void Build_ConfigurationAndMetadata_AreApplied()
    {
        //Arrange
        ProviderBuilder builder = new ProviderBuilder();
        builder.AddDeserializer(Deserialize);
        builder.AddConfiguration(Encoding.UTF8.GetBytes("""{"TableName":"HR.EMPLOYEES","OffsetColumn":"MODIFIED","Delta":true}"""));
        builder.AddMetadata(Encoding.UTF8.GetBytes("""{"OffsetColumn":"MODIFIED","Offset":"1000","OffsetType":"System.Decimal","OracleType":"Decimal"}"""));

        //Act
        IProvider built = builder.Build();
        Provider provider = (Provider)built;

        //Assert
        Assert.That(provider.Configuration!.TableName, Is.EqualTo("HR.EMPLOYEES"));
        Assert.That(provider.Configuration.Clause, Is.EqualTo(Configuration.DefaultClause));
        Assert.That(provider.State.Offset, Is.EqualTo("1000"));
    }

    #endregion
}
