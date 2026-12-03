using System.Text;
using PenguinConverters.Syntra.Lease;

namespace PenguinConverters.Syntra.Lease.Tests;

[TestFixture]
public class FileDataLeaseProviderTests
{
    #region Fields

    private string _folder = string.Empty;
    private FileDataLeaseProvider _provider = null!;

    #endregion

    #region Methods

    [SetUp]
    public void SetUp()
    {
        _folder = Path.Combine(Path.GetTempPath(), "Lease.Tests", Guid.NewGuid().ToString("N"));
        _provider = new FileDataLeaseProvider(_folder);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Test]
    public async Task TryAcquireAsync_NewKey_CreatesTheDataFileAndHasNoContent()
    {
        //Arrange

        //Act
        await using IDataLease? lease = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Assert
        Assert.That(lease, Is.Not.Null);
        Assert.That(lease!.Content, Is.Null);
        Assert.That(lease.Location, Is.EqualTo(Path.Combine(_folder, "ADUser.data")));
        Assert.That(System.IO.File.Exists(lease.Location), Is.True);
    }

    [Test]
    public async Task WriteAsync_ThenAcquireAgain_ReadsWhatWasWritten()
    {
        //Arrange
        byte[] state = Encoding.UTF8.GetBytes("{\"HighestCommittedUSN\":42}");

        await using (IDataLease? first = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None))
        {
            await first!.WriteAsync(state, CancellationToken.None);
        }

        //Act
        await using IDataLease? second = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Assert
        Assert.That(second!.Content, Is.EqualTo(state));
    }

    [Test]
    public async Task TryAcquireAsync_WhileAnotherLeaseHoldsTheData_ReturnsNull()
    {
        //Arrange
        await using IDataLease? held = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Act
        IDataLease? second = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Assert
        Assert.That(held, Is.Not.Null);
        Assert.That(second, Is.Null);
    }

    [Test]
    public async Task TryAcquireAsync_AfterTheHoldIsReleased_Succeeds()
    {
        //Arrange
        IDataLease? first = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);
        await first!.DisposeAsync();

        //Act
        await using IDataLease? second = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Assert
        Assert.That(second, Is.Not.Null);
    }

    [Test]
    public async Task TryAcquireAsync_OtherKey_IsNotBlockedByAHeldKey()
    {
        //Arrange
        await using IDataLease? held = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Act
        await using IDataLease? other = await _provider.TryAcquireAsync(Key("ADGroup"), CancellationToken.None);

        //Assert
        Assert.That(other, Is.Not.Null);
    }

    [Test]
    public async Task TryAcquireAsync_SameNamespaceInTwoConfigurationFiles_LocksEachDataFile()
    {
        //Arrange
        await using IDataLease? full = await _provider.TryAcquireAsync(
            new DataKey("ADPermission-FULL", "ActiveDirectory.ADPermission"), CancellationToken.None);

        //Act
        await using IDataLease? delta = await _provider.TryAcquireAsync(
            new DataKey("ADPermission-DELTA", "ActiveDirectory.ADPermission"), CancellationToken.None);

        //Assert
        Assert.That(full!.Location, Does.EndWith("ADPermission-FULL.data"));
        Assert.That(delta!.Location, Does.EndWith("ADPermission-DELTA.data"));
    }

    [Test]
    public async Task WriteAsync_ShorterContent_ReplacesTheWholeFile()
    {
        //Arrange
        byte[] longer = Encoding.UTF8.GetBytes("0123456789");
        byte[] shorter = Encoding.UTF8.GetBytes("abc");

        await using (IDataLease? lease = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None))
        {
            await lease!.WriteAsync(longer, CancellationToken.None);

            //Act
            await lease.WriteAsync(shorter, CancellationToken.None);
        }

        //Assert
        Assert.That(System.IO.File.ReadAllBytes(Path.Combine(_folder, "ADUser.data")), Is.EqualTo(shorter));
    }

    [Test]
    public async Task HeldDataFile_CannotBeOpenedByAnyoneElse()
    {
        //Arrange
        await using IDataLease? held = await _provider.TryAcquireAsync(Key("ADUser"), CancellationToken.None);

        //Act
        TestDelegateResult result = TryRead(held!.Location);

        //Assert
        Assert.That(result.Failed, Is.True);
    }

    private static DataKey Key(string configurationName)
    {
        return new DataKey(configurationName, "ActiveDirectory." + configurationName);
    }

    private static TestDelegateResult TryRead(string path)
    {
        try
        {
            System.IO.File.ReadAllBytes(path);
            return new TestDelegateResult(false);
        }
        catch (IOException)
        {
            return new TestDelegateResult(true);
        }
    }

    #endregion

    #region Nested Types

    private readonly record struct TestDelegateResult(bool Failed);

    #endregion
}
