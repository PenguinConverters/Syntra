using System.Net;
using System.Net.Sockets;
using DnsClient;
using DnsClient.Protocol;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// Resolves directory server names through the name servers of the operating system.
/// </summary>
public sealed class DomainNameResolver : IDomainNameResolver
{
    #region Constants

    /// <summary>
    /// The service record naming the domain controllers of a domain; the placeholder takes the
    /// DNS name of the domain.
    /// </summary>
    public const string DomainServicePattern = "_ldap._tcp.dc._msdcs.{0}";

    /// <summary>
    /// The service record naming the domain controllers serving a site; the placeholders take the
    /// site and the DNS name of the domain.
    /// </summary>
    public const string SiteServicePattern = "_ldap._tcp.{0}._sites.dc._msdcs.{1}";

    #endregion

    #region Methods

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetDomainControllersAsync(
        string domainName, string? siteName, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(domainName);

        if (IPAddress.TryParse(domainName, out _))
        {
            return [];
        }

        string query = string.IsNullOrWhiteSpace(siteName)
            ? string.Format(System.Globalization.CultureInfo.InvariantCulture, DomainServicePattern, domainName)
            : string.Format(System.Globalization.CultureInfo.InvariantCulture, SiteServicePattern, siteName, domainName);

        try
        {
            LookupClient client = new LookupClient();
            IDnsQueryResponse response = await client
                .QueryAsync(query, QueryType.SRV, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            if (response.HasError)
            {
                return [];
            }

            return Order(response.Answers.SrvRecords()
                .Select(record => (Host: record.Target.Value.TrimEnd('.'), (int)record.Priority, (int)record.Weight))
                .Where(record => record.Host.Length > 0)
                .ToList());
        }
        catch (Exception ex) when (ex is DnsResponseException or SocketException or InvalidOperationException or ArgumentException)
        {
            return [];
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetHostNamesAsync(string name, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        List<string> hostNames = [];
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            IPAddress[] addresses = await Dns.GetHostAddressesAsync(name, cancellationToken).ConfigureAwait(false);

            if (addresses.Length == 1)
            {
                return [name];
            }

            foreach (IPAddress address in addresses)
            {
                try
                {
                    IPHostEntry host = await Dns.GetHostEntryAsync(address.ToString(), cancellationToken).ConfigureAwait(false);

                    if (!string.IsNullOrWhiteSpace(host.HostName) && seen.Add(host.HostName))
                    {
                        hostNames.Add(host.HostName);
                    }
                }
                catch (SocketException)
                {
                    if (seen.Add(address.ToString()))
                    {
                        hostNames.Add(address.ToString());
                    }
                }
            }
        }
        catch (Exception ex) when (ex is SocketException or ArgumentException)
        {
            return [name];
        }

        return hostNames.Count > 0 ? hostNames : [name];
    }

    /// <summary>
    /// Orders service records the way their priority and weight ask for: lower priority first,
    /// and within one priority a random order in which a record is drawn in proportion to its weight.
    /// </summary>
    /// <param name="records">The records.</param>
    /// <returns>The host names in the order to try them.</returns>
    public static IReadOnlyList<string> Order(IReadOnlyList<(string Host, int Priority, int Weight)> records)
    {
        List<string> ordered = [];

        foreach (IGrouping<int, (string Host, int Priority, int Weight)> priority in records
            .GroupBy(record => record.Priority)
            .OrderBy(group => group.Key))
        {
            List<(string Host, int Priority, int Weight)> remaining = priority.ToList();

            while (remaining.Count > 0)
            {
                int total = remaining.Sum(record => record.Weight + 1);
                int draw = Random.Shared.Next(total);
                int index = 0;

                while (draw >= remaining[index].Weight + 1)
                {
                    draw -= remaining[index].Weight + 1;
                    index++;
                }

                if (!ordered.Contains(remaining[index].Host, StringComparer.OrdinalIgnoreCase))
                {
                    ordered.Add(remaining[index].Host);
                }

                remaining.RemoveAt(index);
            }
        }

        return ordered;
    }

    #endregion
}
