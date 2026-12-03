using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PenguinConverters.Syntra.Lease;
using PenguinConverters.Syntra.Logging.File;

namespace PenguinConverters.Syntra.Host.Service;

/// <summary>
/// Entry point for the Syntra background service host.
/// Supports running as a Windows Service or a Linux systemd daemon.
/// </summary>
public static class Program
{
    #region Methods

    /// <summary>
    /// Configures and starts the generic host with Windows Service and systemd support.
    /// </summary>
    /// <param name="args">Command-line arguments passed to the host builder.</param>
    public static void Main(string[] args)
    {
        IHostBuilder hostBuilder = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
            .ConfigureLogging((context, logging) =>
            {
                logging.AddFileLogger(context.Configuration.GetSection("Logging:File"));
            })
            .UseWindowsService()
            .UseSystemd()
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<IDataLeaseProvider>(
                    DataStoreOptions.FromConfiguration(context.Configuration.GetSection("Data")).CreateProvider());
                services.AddHostedService<Worker>();
            });

        IHost host = hostBuilder.Build();
        host.Run();
    }

    #endregion
}
