// -----------------------------------------------------------------------
// <copyright file="SchemaAdvisorTests.cs" company="Penguin Converters AG">
//     Copyright (c) Penguin Converters AG. All rights reserved.
// </copyright>
// <author>Syntra Team</author>
// -----------------------------------------------------------------------

using PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis;
using PenguinConverters.Syntra.Consumer.SchemaDesigner.Design;
using PenguinConverters.Syntra.Core.Entities;

namespace PenguinConverters.Syntra.Consumer.SchemaDesigner.Tests.Design;

[TestFixture]
public class SchemaAdvisorTests
{
    #region Methods

    private static TableProposal Propose(Configuration configuration, params Dictionary<string, object?>[] entities)
    {
        IEnumerable<string> keys = StatedColumn.Resolve(configuration)
            .Where(column => column.IsKey && column.Property is not null)
            .Select(column => column.Property!);

        SourceProfile profile = new SourceProfile(keys, configuration.DistinctLimit, configuration.Samples);

        foreach (Dictionary<string, object?> properties in entities)
        {
            profile.Add(new Entity(properties));
        }

        return SchemaAdvisor.Propose(profile, configuration);
    }

    private static ColumnProposal Column(TableProposal proposal, string name)
    {
        return proposal.Columns.Single(column => column.Name == name);
    }

    private static Dictionary<string, object?> Row(string name, object? value)
    {
        return new Dictionary<string, object?> { [name] = value };
    }

    [Test]
    public void Propose_SmallIntegers_AreNotNarrowedBelow32Bits()
    {
        //Act - every value fits a byte, but the sample is not the domain.
        TableProposal proposal = Propose(new Configuration(), Row("EmployeeNumber", 1), Row("EmployeeNumber", 200));

        //Assert
        Assert.That(Column(proposal, "EmployeeNumber").Type, Is.EqualTo(LogicalType.Integer32),
            "narrowing to the sample overflows the first time a larger value arrives");
    }

    [TestCase(2147483648L)]
    [TestCase(-2147483649L)]
    public void Propose_IntegerBeyond32Bits_Widens(long value)
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("Counter", 1), Row("Counter", value));

        //Assert
        Assert.That(Column(proposal, "Counter").Type, Is.EqualTo(LogicalType.Integer64));
    }

    [Test]
    public void Propose_IntegersDeliveredAs64Bit_Stay64BitHoweverSmall()
    {
        //Act - a counter the source declares as 64-bit that happens to be zero everywhere.
        TableProposal proposal = Propose(new Configuration(), Row("badPasswordTime", 0L), Row("badPasswordTime", 0L));

        //Assert
        Assert.That(Column(proposal, "badPasswordTime").Type, Is.EqualTo(LogicalType.Integer64));
    }

    [Test]
    public void Propose_TextHoldingDates_RecommendsATimestampAndSaysWhy()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("created", "2026-01-05T10:00:00Z"), Row("created", "2026-02-01T08:30:00.250Z"));
        ColumnProposal column = Column(proposal, "created");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(column.Type, Is.EqualTo(LogicalType.Timestamp));
            Assert.That(column.Scale, Is.EqualTo(3));
            Assert.That(column.Nullable, Is.False);
            Assert.That(column.Notes, Has.Some.Contains("Delivered as text"));
        });
    }

    [Test]
    public void Propose_DatesWithAnOffset_KeepTheOffset()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("at", "2026-01-05T10:00:00+01:00"));

        //Assert
        Assert.That(Column(proposal, "at").Type, Is.EqualTo(LogicalType.TimestampWithOffset));
    }

    [Test]
    public void Propose_IntegersAndDecimals_RecommendADecimalWithHeadroom()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("amount", "12345.50"), Row("amount", 7));
        ColumnProposal column = Column(proposal, "amount");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(column.Type, Is.EqualTo(LogicalType.Decimal));
            Assert.That(column.Scale, Is.EqualTo(2));
            Assert.That(column.Precision, Is.EqualTo(9));
        });
    }

    [Test]
    public void Propose_MixedKinds_FallBackToTextAndNameTheMix()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("employeeID", "1000001"), Row("employeeID", "X500123"));
        ColumnProposal column = Column(proposal, "employeeID");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(column.Type, Is.EqualTo(LogicalType.Text));
            Assert.That(column.Notes, Has.Some.Contains("mixed kinds"));
        });
    }

    [Test]
    public void Propose_Text_LeavesRoomAndTurnsUnicodeOnlyWhenSeen()
    {
        //Act
        TableProposal proposal = Propose(
            new Configuration { LengthMargin = 25 },
            new Dictionary<string, object?> { ["sn"] = "Müller", ["mail"] = new string('a', 60) });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Column(proposal, "sn").Unicode, Is.True);
            Assert.That(Column(proposal, "sn").Length, Is.EqualTo(16));
            Assert.That(Column(proposal, "mail").Unicode, Is.False);
            Assert.That(Column(proposal, "mail").Length, Is.EqualTo(128), "60 characters plus a quarter no longer fit 64");
        });
    }

    [TestCase(1, 0, 16)]
    [TestCase(16, 0, 16)]
    [TestCase(17, 0, 32)]
    [TestCase(4000, 0, 4000)]
    [TestCase(7000, 0, 8000)]
    public void RoundLength_RoundsUpToTheNextStep(int longest, int margin, int expected)
    {
        //Assert
        Assert.That(SchemaAdvisor.RoundLength(longest, margin), Is.EqualTo(expected));
    }

    [Test]
    public void RoundLength_BeyondEveryStep_HasNoBound()
    {
        //Assert
        Assert.That(SchemaAdvisor.RoundLength(9000, 0), Is.Null);
    }

    [Test]
    public void Propose_PropertyMissingFromSomeEntities_IsOptional()
    {
        //Act
        TableProposal proposal = Propose(
            new Configuration(),
            new Dictionary<string, object?> { ["id"] = 1, ["mail"] = "a@example.com" },
            new Dictionary<string, object?> { ["id"] = 2 });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(Column(proposal, "id").Nullable, Is.False);
            Assert.That(Column(proposal, "mail").Nullable, Is.True);
            Assert.That(Column(proposal, "mail").Notes, Has.Some.Contains("Absent from 1 of 2"));
        });
    }

    [Test]
    public void Propose_EmptyStringsInATypedProperty_MakeItOptional()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("count", "5"), Row("count", string.Empty));
        ColumnProposal column = Column(proposal, "count");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(column.Type, Is.EqualTo(LogicalType.Integer32));
            Assert.That(column.Nullable, Is.True);
        });
    }

    [Test]
    public void Propose_MultiValuedProperty_IsTextSizedForItsJson()
    {
        //Act
        TableProposal proposal = Propose(new Configuration(), Row("objectClass", new object?[] { "top", "person" }));
        ColumnProposal column = Column(proposal, "objectClass");

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(column.Type, Is.EqualTo(LogicalType.Text));
            Assert.That(column.Notes, Has.Some.Contains("Multi-valued, up to 2 values"));
        });
    }

    [Test]
    public void Propose_NoKeyStated_SuggestsTheUniqueIdentifier()
    {
        //Act
        TableProposal proposal = Propose(
            new Configuration(),
            new Dictionary<string, object?> { ["name"] = "a", ["objectGUID"] = "d4248947-6dfd-4476-b73e-56825eaf225c", ["city"] = "Zurich" },
            new Dictionary<string, object?> { ["name"] = "b", ["objectGUID"] = "12bd4437-2a16-4ccd-ab1b-84d8c8e9ba3e", ["city"] = "Zurich" });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(proposal.KeyOrigin, Is.EqualTo(KeyOrigin.Suggested));
            Assert.That(proposal.Key.Select(column => column.Name), Is.EqualTo(new[] { "objectGUID" }));
            Assert.That(proposal.KeyCandidates, Is.EquivalentTo(new[] { "name", "objectGUID" }));
        });
    }

    [Test]
    public void Propose_KeyOnCommandLine_WinsOverTheConfigurationAndIsChecked()
    {
        //Arrange
        Configuration configuration = new Configuration
        {
            Key = "number, country",
            PrimaryKeys = new Dictionary<string, string?> { ["id"] = null }
        };

        //Act
        TableProposal proposal = Propose(
            configuration,
            new Dictionary<string, object?> { ["id"] = 1, ["country"] = "CH", ["number"] = 1 },
            new Dictionary<string, object?> { ["id"] = 2, ["country"] = "CH", ["number"] = 1 },
            new Dictionary<string, object?> { ["id"] = 3, ["country"] = "DE", ["number"] = 1 });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(proposal.KeyOrigin, Is.EqualTo(KeyOrigin.CommandLine));
            Assert.That(proposal.Key.Select(column => column.Name), Is.EqualTo(new[] { "number", "country" }), "the key keeps the order it was stated in");
            Assert.That(proposal.Profile.KeyDuplicates, Is.EqualTo(1));
            Assert.That(proposal.Notes, Has.Some.Contains("does not identify the entities"));
        });
    }

    [Test]
    public void Propose_KeyOfTheTargetSection_IsUsedWithItsMappingAndConstants()
    {
        //Arrange
        Configuration configuration = new Configuration
        {
            TableName = "AZMember",
            PrimaryKeys = new Dictionary<string, string?> { ["MemberId"] = "<%id%>", ["ObjectClass"] = "Group" }
        };

        //Act
        TableProposal proposal = Propose(configuration, Row("id", "a"), Row("id", "b"));

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(proposal.Name, Is.EqualTo("AZMember"));
            Assert.That(proposal.KeyOrigin, Is.EqualTo(KeyOrigin.Configuration));
            Assert.That(proposal.Key.Select(column => column.Name), Is.EqualTo(new[] { "MemberId", "ObjectClass" }));
            Assert.That(Column(proposal, "MemberId").Notes, Has.Some.Contains("Filled from the property 'id'"));
            Assert.That(Column(proposal, "ObjectClass").Notes, Has.Some.Contains("constant 'Group'"));
            Assert.That(proposal.Notes, Has.Some.Contains("identified every one of the 2 entities"));
        });
    }

    [Test]
    public void Propose_NothingAnalysed_HasNoColumnsAndNoKey()
    {
        //Act
        TableProposal proposal = Propose(new Configuration { ObjectNamespace = "AD.Users" });

        //Assert
        Assert.Multiple(() =>
        {
            Assert.That(proposal.Name, Is.EqualTo("ADUsers"));
            Assert.That(proposal.Columns, Is.Empty);
            Assert.That(proposal.KeyOrigin, Is.EqualTo(KeyOrigin.None));
        });
    }

    #endregion
}
