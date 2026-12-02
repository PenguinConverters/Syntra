// -----------------------------------------------------------------------
// <copyright file="ConsumerTests.cs" company="Penguin Converters AG">
//     Copyright (c) Penguin Converters AG. All rights reserved.
// </copyright>
// <author>Syntra Team</author>
// -----------------------------------------------------------------------

using System.Runtime.CompilerServices;
using System.Text;
using PenguinConverters.Syntra.Core.Entities;
using PenguinConverters.Syntra.Core.Source;
using PenguinConverters.Syntra.Core.Target;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Tests;

[TestFixture]
public class ConsumerTests
{
    #region Methods

    private static async Task<(string Output, FakeProvider Provider)> RunAsync(string section, IEnumerable<IEntity> entities, bool hadErrors = false)
    {
        Func<byte[], Type, object> deserializer = (bytes, type) => new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .WithCaseInsensitivePropertyMatching()
            .IgnoreUnmatchedProperties()
            .Build()
            .Deserialize(Encoding.UTF8.GetString(bytes), type)!;

        ConsumerBuilder builder = new ConsumerBuilder();
        builder.AddDeserializer(deserializer);
        builder.AddConfiguration(Encoding.UTF8.GetBytes(section));
        builder.AddMetadata(null);

        IConsumer consumer = builder.Build();
        StringWriter output = new StringWriter();
        ((Consumer)consumer).Output = output;

        FakeProvider provider = new FakeProvider(entities, hadErrors);
        await consumer.SynchronizeAsync(provider);
        await consumer.FinalizeAsync(provider);

        return (output.ToString(), provider);
    }

    private static List<IEntity> Users(int count)
    {
        List<IEntity> users = new List<IEntity>();

        for (int index = 1; index <= count; index++)
        {
            users.Add(new Entity($"CN=user{index}", new Dictionary<string, object?>
            {
                ["objectGUID"] = Guid.NewGuid().ToString(),
                ["sAMAccountName"] = $"user{index}",
                ["whenCreated"] = new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc).AddDays(index),
                ["userAccountControl"] = 512,
                ["ADUserNote"] = "note"
            }));
        }

        return users;
    }

    [Test]
    public async Task Run_AsksTheProviderForEveryProperty()
    {
        //Act
        (string _, FakeProvider provider) = await RunAsync("type: x", Users(2));

        //Assert
        Assert.That(provider.Requested, Is.EqualTo(new[] { PropertySelection.All }));
    }

    [Test]
    public async Task Run_EntitiesWithDifferentIdentifiers_FormOneProposal()
    {
        //Act
        (string output, FakeProvider _) = await RunAsync("type: x\ntableName: ADUser", Users(3));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Schema proposal: ADUser"));
            Assert.That(output, Does.Contain("Entities analysed : 3"));
            Assert.That(output.Split("Schema proposal:").Length - 1, Is.EqualTo(1), "one proposal, not one per entity");
            Assert.That(output, Does.Contain(Consumer.Caveat));
        });
    }

    [Test]
    public async Task Run_WithoutDialect_WritesNoTableDefinition()
    {
        //Act
        (string output, FakeProvider _) = await RunAsync("type: x\ntableName: ADUser", Users(2));

        //Assert
        Assert.That(output, Does.Not.Contain("CREATE TABLE"));
    }

    [Test]
    public async Task Run_WithSqlServerDialect_WritesTheTableTheConsumerFills()
    {
        //Act
        (string output, FakeProvider _) = await RunAsync("type: x\ntableName: ADUser\ndialect: mssql\nkey: objectGUID", Users(2));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("CREATE TABLE [dbo].[ADUser]"));
            Assert.That(output, Does.Contain("[ADUserId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_ADUser_ADUserId] DEFAULT NEWSEQUENTIALID()"));
            Assert.That(output, Does.Contain("[ADUserUpdated] DATETIME2 NULL CONSTRAINT [DF_ADUser_ADUserUpdated] DEFAULT SYSUTCDATETIME()"));
            Assert.That(output, Does.Contain("IF NOT EXISTS (SELECT 1 FROM Inserted) RETURN;"), "the trigger does nothing for an update that touched no row");
            Assert.That(output, Does.Contain("JOIN Inserted SRC ON SRC.[ADUserId] = DST.[ADUserId]"));
            Assert.That(output, Does.Contain("CONSTRAINT [PK_ADUser] PRIMARY KEY CLUSTERED ([ADUserId] ASC)"), "the internal primary key");
            Assert.That(output, Does.Contain("[objectGUID] UNIQUEIDENTIFIER NOT NULL"));
            Assert.That(output, Does.Contain("[whenCreated] DATETIME2(0) NOT NULL"));
            Assert.That(output, Does.Contain("[userAccountControl] INT NOT NULL"));
            Assert.That(output, Does.Contain("CONSTRAINT [UQ_ADUser_objectGUID] UNIQUE NONCLUSTERED ([objectGUID] ASC)"), "the anchor, unique by a constraint that creates its index");
            Assert.That(output, Does.Contain("Trigger_ADUser_ADUserUpdated-UPDATE"));
            Assert.That(output, Does.Contain("deletedColumnName: \"ADUserDeleted\""));
            Assert.That(output, Does.Contain("  properties:\n    ADUserNote:".ReplaceLineEndings()),
                "a column named after the table is left to the database unless the target section states it");
        });
    }

    [Test]
    public async Task Run_WithSampleSize_StopsReading()
    {
        //Act
        (string output, FakeProvider provider) = await RunAsync("type: x\nsampleSize: 5", Users(50));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(provider.Delivered, Is.EqualTo(5));
            Assert.That(output, Does.Contain("stopped after 5 entities"));
        });
    }

    [Test]
    public async Task Run_ProviderWithErrors_SaysSo()
    {
        //Act
        (string output, FakeProvider _) = await RunAsync("type: x", Users(2), true);

        //Assert
        Assert.That(output, Does.Contain("The source reported errors"));
    }

    [Test]
    public async Task Run_TargetSectionOfAnotherShape_IsIgnoredRatherThanFatal()
    {
        //Act - 'properties' is a list here, which no table target writes.
        (string output, FakeProvider _) = await RunAsync("type: x\nproperties:\n  - a\n  - b", Users(2));

        //Assert
        Assert.That(output, Does.Contain("Entities analysed : 2"));
    }

    [Test]
    public async Task Run_NoEntities_ReportsThatThereIsNothingToRecommend()
    {
        //Act
        (string output, FakeProvider _) = await RunAsync("type: x\ndialect: mssql", []);

        //Assert
        Assert.That(output, Does.Contain("The source delivered no entity"));
    }

    #endregion

    #region Nested Types

    private sealed class FakeProvider : IProvider
    {
        #region Fields

        private readonly IEnumerable<IEntity> _entities;

        #endregion

        #region Constructors

        public FakeProvider(IEnumerable<IEntity> entities, bool hadErrors)
        {
            _entities = entities;
            HadErrors = hadErrors;
        }

        #endregion

        #region Properties

        public byte[]? Metadata => null;

        public bool HadErrors { get; }

        public string[] Requested { get; private set; } = [];

        public int Delivered { get; private set; }

        #endregion

        #region Methods

        public async IAsyncEnumerable<IEntity> RetrieveAsync(IEnumerable<string> properties, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            Requested = properties.ToArray();

            foreach (IEntity entity in _entities)
            {
                await Task.Yield();
                Delivered++;
                yield return entity;
            }
        }

        #endregion
    }

    #endregion
}
