using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using Novell.Directory.Ldap.Controls;
using NovellLdap = Novell.Directory.Ldap;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// An <see cref="ILdapClient"/> carried by the managed <c>Novell.Directory.Ldap</c> library.
/// </summary>
/// <remarks>
/// The library needs no native LDAP client and speaks LDAPS through the runtime's own TLS stack,
/// validating the server certificate against the trust store of the operating system. It binds
/// with a user name and password; it cannot bind as the account the process runs under.
/// </remarks>
public sealed class NovellLdapClient : ILdapClient
{
    #region Constants

    /// <summary>
    /// The object identifier of the control that includes tombstones in a search result.
    /// </summary>
    private const string ShowDeletedOid = "1.2.840.113556.1.4.417";

    /// <summary>
    /// The object identifier of the simple paged results control.
    /// </summary>
    private const string PagedResultsOid = "1.2.840.113556.1.4.319";

    /// <summary>
    /// The object identifier of the control that selects the parts of <c>nTSecurityDescriptor</c> returned.
    /// </summary>
    private const string SecurityDescriptorFlagsOid = "1.2.840.113556.1.4.801";

    /// <summary>
    /// The BER tag of a constructed sequence.
    /// </summary>
    private const byte BerSequence = 0x30;

    /// <summary>
    /// The BER tag of an integer.
    /// </summary>
    private const byte BerInteger = 0x02;

    #endregion

    #region Fields

    private NovellLdap.LdapConnection? _connection;
    private LdapClientSettings? _settings;

    #endregion

    #region Methods

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">Thrown when no credential is supplied.</exception>
    public async Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (credential is null)
        {
            throw new InvalidOperationException(
                "The Novell LDAP client binds with a user name and password only. Configure Username and " +
                "Password, or select the Microsoft LDAP client on a Windows host to bind as the service account.");
        }

        NovellLdap.LdapConnectionOptions options = new NovellLdap.LdapConnectionOptions();

        if (settings.SecureSocketLayer)
        {
            options.UseSsl();
        }

        NovellLdap.LdapConnection connection = new NovellLdap.LdapConnection(options)
        {
            ConnectionTimeout = ToMilliseconds(settings.Timeout)
        };

        try
        {
            await connection.ConnectAsync(settings.Server, settings.Port, cancellationToken).ConfigureAwait(false);

            string userName = string.IsNullOrEmpty(credential.Domain)
                ? credential.UserName
                : $"{credential.Domain}\\{credential.UserName}";

            await connection
                .BindAsync(NovellLdap.LdapConnection.LdapV3, userName, credential.Password, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (NovellLdap.LdapException exception)
        {
            connection.Dispose();
            throw Translate(exception, $"Binding to '{settings.Server}:{settings.Port}' failed");
        }
        catch
        {
            connection.Dispose();
            throw;
        }

        _connection = connection;
        _settings = settings;
    }

    /// <inheritdoc />
    public async Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        NovellLdap.LdapConnection connection = GetConnection();

        NovellLdap.LdapSearchConstraints constraints = new NovellLdap.LdapSearchConstraints
        {
            BatchSize = 0,
            MaxResults = 0,
            ReferralFollowing = _settings!.ReferralChasing != ReferralChasingOptions.None,
            TimeLimit = ToMilliseconds(_settings.Timeout)
        };

        List<NovellLdap.LdapControl> controls = new List<NovellLdap.LdapControl>(2);

        if (query.PageSize > 0)
        {
            controls.Add(new SimplePagedResultsControl(query.PageSize, cookie));
        }

        if (query.ShowDeleted)
        {
            controls.Add(new NovellLdap.LdapControl(ShowDeletedOid, true, null));
        }

        if (query.SecurityDescriptorFlags != SecurityMasks.None)
        {
            controls.Add(new NovellLdap.LdapControl(
                SecurityDescriptorFlagsOid, true, EncodeSecurityDescriptorFlags(query.SecurityDescriptorFlags)));
        }

        if (controls.Count > 0)
        {
            constraints.SetControls(controls.ToArray());
        }

        string[]? attributes = query.Attributes is null || query.Attributes.Count == 0
            ? null
            : query.Attributes.ToArray();

        int scope = query.Scope switch
        {
            SearchScope.Base => NovellLdap.LdapConnection.ScopeBase,
            SearchScope.OneLevel => NovellLdap.LdapConnection.ScopeOne,
            _ => NovellLdap.LdapConnection.ScopeSub
        };

        List<SearchEntry> entries = new List<SearchEntry>();
        byte[]? nextCookie = null;

        try
        {
            NovellLdap.ILdapSearchResults results = await connection
                .SearchAsync(query.BaseDn, scope, query.Filter, attributes, false, constraints, cancellationToken)
                .ConfigureAwait(false);

            while (await results.HasMoreAsync(cancellationToken).ConfigureAwait(false))
            {
                NovellLdap.LdapEntry entry;

                try
                {
                    entry = await results.NextAsync(cancellationToken).ConfigureAwait(false);
                }
                catch (NovellLdap.LdapReferralException)
                {
                    continue;
                }

                NovellLdap.LdapAttributeSet attributeSet = entry.GetAttributeSet();

                Dictionary<string, byte[][]> values = new Dictionary<string, byte[][]>(
                    attributeSet.Count, StringComparer.OrdinalIgnoreCase);

                foreach (NovellLdap.LdapAttribute attribute in attributeSet.Values)
                {
                    values[attribute.Name] = attribute.ByteValueArray;
                }

                entries.Add(new SearchEntry(entry.Dn, values));
            }

            nextCookie = ReadCookie(results.ResponseControls);
        }
        catch (NovellLdap.LdapException exception)
        {
            throw Translate(exception, $"The search of '{query.BaseDn}' with filter '{query.Filter}' failed");
        }

        return new SearchPage(entries, nextCookie);
    }

    /// <inheritdoc />
    public async Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        NovellLdap.LdapConnection connection = GetConnection();
        NovellLdap.LdapAttributeSet attributeSet = new NovellLdap.LdapAttributeSet();

        foreach (AttributeChange attribute in attributes)
        {
            attributeSet.Add(CreateAttribute(attribute));
        }

        try
        {
            await connection
                .AddAsync(new NovellLdap.LdapEntry(distinguishedName, attributeSet), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (NovellLdap.LdapException exception)
        {
            throw Translate(exception, $"Creating '{distinguishedName}' failed");
        }
    }

    /// <inheritdoc />
    public async Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(changes);

        NovellLdap.LdapConnection connection = GetConnection();
        NovellLdap.LdapModification[] modifications = new NovellLdap.LdapModification[changes.Count];

        for (int index = 0; index < changes.Count; index++)
        {
            int operation = changes[index].Operation switch
            {
                AttributeOperation.Add => NovellLdap.LdapModification.Add,
                AttributeOperation.Delete => NovellLdap.LdapModification.Delete,
                _ => NovellLdap.LdapModification.Replace
            };

            modifications[index] = new NovellLdap.LdapModification(operation, CreateAttribute(changes[index]));
        }

        try
        {
            await connection.ModifyAsync(distinguishedName, modifications, cancellationToken).ConfigureAwait(false);
        }
        catch (NovellLdap.LdapException exception)
        {
            throw Translate(exception, $"Modifying '{distinguishedName}' failed");
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
    {
        NovellLdap.LdapConnection connection = GetConnection();

        try
        {
            await connection.DeleteAsync(distinguishedName, cancellationToken).ConfigureAwait(false);
        }
        catch (NovellLdap.LdapException exception)
        {
            throw Translate(exception, $"Deleting '{distinguishedName}' failed");
        }
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _connection?.Dispose();
        _connection = null;

        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Returns the bound connection.
    /// </summary>
    /// <returns>The bound connection.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the client has not been connected.</exception>
    private NovellLdap.LdapConnection GetConnection()
    {
        return _connection
            ?? throw new InvalidOperationException("The LDAP client is not connected.");
    }

    /// <summary>
    /// Builds a library attribute from the values of a change, each as text or as bytes.
    /// </summary>
    /// <param name="change">The attribute and its values.</param>
    /// <returns>The library attribute.</returns>
    private static NovellLdap.LdapAttribute CreateAttribute(AttributeChange change)
    {
        NovellLdap.LdapAttribute attribute = new NovellLdap.LdapAttribute(change.Name);

        foreach (object value in change.Values)
        {
            if (value is byte[] bytes)
            {
                attribute.AddValue(bytes);
            }
            else
            {
                attribute.AddValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty);
            }
        }

        return attribute;
    }

    /// <summary>
    /// Reads the cookie that continues a paged search from the controls of a search response.
    /// </summary>
    /// <param name="controls">The response controls, or <c>null</c> when the server returned none.</param>
    /// <returns>The cookie, or <c>null</c> when the search is complete.</returns>
    private static byte[]? ReadCookie(NovellLdap.LdapControl[]? controls)
    {
        if (controls is null)
        {
            return null;
        }

        foreach (NovellLdap.LdapControl control in controls)
        {
            SimplePagedResultsControl? paged = control as SimplePagedResultsControl;

            if (paged is null && string.Equals(control.Id, PagedResultsOid, StringComparison.Ordinal))
            {
                paged = new SimplePagedResultsControl(control.Id, control.Critical, control.GetValue());
            }

            if (paged is not null)
            {
                return paged.Cookie is null || paged.Cookie.Length == 0 ? null : paged.Cookie;
            }
        }

        return null;
    }

    /// <summary>
    /// Encodes the value of the security descriptor flags control: a BER sequence holding the
    /// flags as one integer.
    /// </summary>
    /// <param name="flags">The parts of the security descriptor to return.</param>
    /// <returns>The encoded control value.</returns>
    public static byte[] EncodeSecurityDescriptorFlags(SecurityMasks flags)
    {
        List<byte> integer = new List<byte>(5);
        int value = (int)flags;

        do
        {
            integer.Insert(0, (byte)(value & 0xFF));
            value >>= 8;
        }
        while (value != 0);

        if ((integer[0] & 0x80) != 0)
        {
            integer.Insert(0, 0);
        }

        List<byte> encoded = new List<byte>(integer.Count + 4)
        {
            BerSequence,
            (byte)(integer.Count + 2),
            BerInteger,
            (byte)integer.Count
        };

        encoded.AddRange(integer);

        return encoded.ToArray();
    }

    /// <summary>
    /// Converts a time span to whole milliseconds within the range the library accepts.
    /// </summary>
    /// <param name="timeout">The time span to convert.</param>
    /// <returns>The milliseconds, or <c>0</c> for no limit.</returns>
    private static int ToMilliseconds(TimeSpan timeout)
    {
        if (timeout <= TimeSpan.Zero)
        {
            return 0;
        }

        return timeout.TotalMilliseconds >= int.MaxValue ? int.MaxValue : (int)timeout.TotalMilliseconds;
    }

    /// <summary>
    /// Converts a failure reported by the library into a <see cref="DirectoryRequestException"/>.
    /// </summary>
    /// <param name="exception">The exception raised by the library.</param>
    /// <param name="failure">The description of what was being attempted.</param>
    /// <returns>The exception to throw.</returns>
    private static DirectoryRequestException Translate(NovellLdap.LdapException exception, string failure)
    {
        string message = string.IsNullOrWhiteSpace(exception.LdapErrorMessage)
            ? $"{failure}: {exception.Message}"
            : $"{failure}: {exception.Message} ({exception.LdapErrorMessage})";

        return new DirectoryRequestException(message, exception.ResultCode, exception);
    }

    #endregion
}
