using Microsoft.Extensions.Configuration;
using PenguinConverters.Syntra.Lease;

namespace PenguinConverters.Syntra.Lease.Tests;

[TestFixture]
public class DataStoreOptionsTests
{
    #region Methods

    [Test]
    public void CreateProvider_DefaultOptions_IsAFileStoreBesideTheExecutable()
    {
        //Arrange
        DataStoreOptions options = new DataStoreOptions();

        //Act
        IDataLeaseProvider provider = options.CreateProvider();

        //Assert
        Assert.That(provider, Is.TypeOf<FileDataLeaseProvider>());
        Assert.That(provider.Describe(new DataKey("ADUser", "ActiveDirectory.ADUser")), Is.EqualTo(Path.Combine(AppContext.BaseDirectory, "Data", "ADUser.data")));
    }

    [Test]
    public void CreateProvider_AzureBlobWithContainerUri_IsABlobStore()
    {
        //Arrange
        DataStoreOptions options = new DataStoreOptions
        {
            Store = "azureblob",
            ContainerUri = "https://account.blob.core.windows.net/syntra-data"
        };

        //Act
        IDataLeaseProvider provider = options.CreateProvider();

        //Assert
        Assert.That(provider, Is.TypeOf<BlobDataLeaseProvider>());
        Assert.That(provider.Describe(new DataKey("ADUser", "ActiveDirectory.ADUser")), Is.EqualTo("https://account.blob.core.windows.net/syntra-data/ActiveDirectory.ADUser"));
    }

    [TestCase("AzureBlob", null, 60, "ContainerUri")]
    [TestCase("AzureBlob", "https://account.blob.core.windows.net/syntra-data", 10, "LeaseSeconds")]
    [TestCase("AzureBlob", "https://account.blob.core.windows.net/syntra-data", 61, "LeaseSeconds")]
    [TestCase("Table", null, 60, "Table")]
    public void CreateProvider_IncompleteOrUnknownStore_NamesTheSetting(string store, string? containerUri, int leaseSeconds, string named)
    {
        //Arrange
        DataStoreOptions options = new DataStoreOptions { Store = store, ContainerUri = containerUri, LeaseSeconds = leaseSeconds };

        //Act

        //Assert
        Assert.That(() => options.CreateProvider(), Throws.InvalidOperationException.With.Message.Contain(named));
    }

    [Test]
    public void FromConfiguration_BindsTheDataSection()
    {
        //Arrange
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Data:Store"] = "AzureBlob",
                ["Data:ContainerUri"] = "https://account.blob.core.windows.net/syntra-data",
                ["Data:LeaseSeconds"] = "30"
            })
            .Build();

        //Act
        DataStoreOptions options = DataStoreOptions.FromConfiguration(configuration.GetSection("Data"));

        //Assert
        Assert.That(options.Store, Is.EqualTo("AzureBlob"));
        Assert.That(options.LeaseSeconds, Is.EqualTo(30));
        Assert.That(options.CreateProvider(), Is.TypeOf<BlobDataLeaseProvider>());
    }

    #endregion
}
