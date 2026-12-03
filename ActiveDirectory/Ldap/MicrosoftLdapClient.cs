using System.DirectoryServices.Protocols;
using System.Net;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// An <see cref="ILdapClient"/> carried by <c>System.DirectoryServices.Protocols</c>.
/// </summary>
/// <remarks>
/// The bind is synchronous because the library offers no asynchronous one; it happens once per
/// session. Every request after it is sent through
/// <see cref="LdapConnectionExtensions.SendRequestAsync(LdapConnection, DirectoryRequest, CancellationToken)"/>.
/// </remarks>
public sealed class MicrosoftLdapClient : ILdapClient
{
    #region Constants

    /// <summary>
    /// The LDAP protocol version spoken.
    /// </summary>
    private const int ProtocolVersion = 3;

    #endregion

    #region Fields

    private LdapConnection? _connection;

    #endregion

    #region Methods

    /// <inheritdoc />
    public Task ConnectAsync(LdapClientSettings settings, NetworkCredential? credential, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);

        cancellationToken.ThrowIfCancellationRequested();

        LdapDirectoryIdentifier identifier = new LdapDirectoryIdentifier(settings.Server, settings.Port, settings.FullyQualifiedDnsHostName, false);
        LdapConnection connection = new LdapConnection(identifier)
        {
            AuthType = settings.AuthenticationType,
            Timeout = settings.Timeout
        };

        try
        {
            connection.SessionOptions.ProtocolVersion = ProtocolVersion;
            connection.SessionOptions.ReferralChasing = settings.ReferralChasing;

            if (settings.SecureSocketLayer)
            {
                connection.SessionOptions.SecureSocketLayer = true;
            }

            if (OperatingSystem.IsWindows())
            {
                connection.SessionOptions.TcpKeepAlive = true;
            }

            if (credential is null)
            {
                connection.Bind();
            }
            else
            {
                connection.Bind(credential);
            }

            connection.AutoBind = false;
        }
        catch (Exception exception) when (exception is LdapException or DirectoryOperationException)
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

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task<SearchPage> SearchAsync(SearchQuery query, byte[]? cookie, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        LdapConnection connection = GetConnection();

        string[]? attributes = query.Attributes is null || query.Attributes.Count == 0
            ? null
            : query.Attributes.ToArray();

        SearchRequest request = new SearchRequest(query.BaseDn, query.Filter, query.Scope, attributes);

        if (query.PageSize > 0)
        {
            PageResultRequestControl pageControl = new PageResultRequestControl(query.PageSize);

            if (cookie is not null)
            {
                pageControl.Cookie = cookie;
            }

            request.Controls.Add(pageControl);
        }

        if (query.ShowDeleted)
        {
            request.Controls.Add(new ShowDeletedControl());
        }

        if (query.SecurityDescriptorFlags != SecurityMasks.None)
        {
            request.Controls.Add(new SecurityDescriptorFlagControl(query.SecurityDescriptorFlags));
        }

        SearchResponse response;

        try
        {
            response = await connection
                .SendRequestAsync<SearchResponse>(request, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is LdapException or DirectoryOperationException)
        {
            throw Translate(exception, $"The search of '{query.BaseDn}' with filter '{query.Filter}' failed");
        }

        List<SearchEntry> entries = new List<SearchEntry>(response.Entries.Count);

        foreach (SearchResultEntry entry in response.Entries)
        {
            Dictionary<string, byte[][]> values = new Dictionary<string, byte[][]>(
                entry.Attributes.Count, StringComparer.OrdinalIgnoreCase);

            foreach (DirectoryAttribute attribute in entry.Attributes.Values)
            {
                values[attribute.Name] = (byte[][])attribute.GetValues(typeof(byte[]));
            }

            entries.Add(new SearchEntry(entry.DistinguishedName, values));
        }

        byte[]? nextCookie = response.Controls
            .OfType<PageResultResponseControl>()
            .FirstOrDefault()?.Cookie;

        return new SearchPage(entries, nextCookie is null || nextCookie.Length == 0 ? null : nextCookie);
    }

    /// <inheritdoc />
    public Task AddAsync(string distinguishedName, IReadOnlyList<AttributeChange> attributes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(attributes);

        DirectoryAttribute[] directoryAttributes = new DirectoryAttribute[attributes.Count];

        for (int index = 0; index < attributes.Count; index++)
        {
            DirectoryAttribute directoryAttribute = new DirectoryAttribute { Name = attributes[index].Name };
            AddValues(directoryAttribute, attributes[index].Values);
            directoryAttributes[index] = directoryAttribute;
        }

        return SendAsync(
            new AddRequest(distinguishedName, directoryAttributes),
            $"Creating '{distinguishedName}' failed",
            cancellationToken);
    }

    /// <inheritdoc />
    public Task ModifyAsync(string distinguishedName, IReadOnlyList<AttributeChange> changes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(changes);

        DirectoryAttributeModification[] modifications = new DirectoryAttributeModification[changes.Count];

        for (int index = 0; index < changes.Count; index++)
        {
            DirectoryAttributeModification modification = new DirectoryAttributeModification
            {
                Name = changes[index].Name,
                Operation = changes[index].Operation switch
                {
                    AttributeOperation.Add => DirectoryAttributeOperation.Add,
                    AttributeOperation.Delete => DirectoryAttributeOperation.Delete,
                    _ => DirectoryAttributeOperation.Replace
                }
            };

            AddValues(modification, changes[index].Values);
            modifications[index] = modification;
        }

        return SendAsync(
            new ModifyRequest(distinguishedName, modifications),
            $"Modifying '{distinguishedName}' failed",
            cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteAsync(string distinguishedName, CancellationToken cancellationToken)
    {
        return SendAsync(
            new DeleteRequest(distinguishedName),
            $"Deleting '{distinguishedName}' failed",
            cancellationToken);
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        _connection?.Dispose();
        _connection = null;

        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Sends a request whose response carries nothing beyond its result code.
    /// </summary>
    /// <param name="request">The request to send.</param>
    /// <param name="failure">The description used when the request fails.</param>
    /// <param name="cancellationToken">A token to signal cancellation.</param>
    /// <returns>A task that completes when the server has accepted the request.</returns>
    private async Task SendAsync(DirectoryRequest request, string failure, CancellationToken cancellationToken)
    {
        LdapConnection connection = GetConnection();

        try
        {
            await connection.SendRequestAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is LdapException or DirectoryOperationException)
        {
            throw Translate(exception, failure);
        }
    }

    /// <summary>
    /// Returns the bound connection.
    /// </summary>
    /// <returns>The bound connection.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the client has not been connected.</exception>
    private LdapConnection GetConnection()
    {
        return _connection
            ?? throw new InvalidOperationException("The LDAP client is not connected.");
    }

    /// <summary>
    /// Adds values to a directory attribute, each as text or as bytes.
    /// </summary>
    /// <param name="attribute">The attribute to add to.</param>
    /// <param name="values">The values to add.</param>
    private static void AddValues(DirectoryAttribute attribute, IReadOnlyList<object> values)
    {
        foreach (object value in values)
        {
            if (value is byte[] bytes)
            {
                attribute.Add(bytes);
            }
            else
            {
                attribute.Add(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? string.Empty);
            }
        }
    }

    /// <summary>
    /// Converts a failure reported by the library into a <see cref="DirectoryRequestException"/>.
    /// </summary>
    /// <param name="exception">The exception raised by the library.</param>
    /// <param name="failure">The description of what was being attempted.</param>
    /// <returns>The exception to throw.</returns>
    private static DirectoryRequestException Translate(Exception exception, string failure)
    {
        int resultCode = exception switch
        {
            DirectoryOperationException operation when operation.Response is not null => (int)operation.Response.ResultCode,
            LdapException ldap => ldap.ErrorCode,
            _ => DirectoryRequestException.Unknown
        };

        string? serverMessage = exception is LdapException ldapException ? ldapException.ServerErrorMessage : null;

        string message = string.IsNullOrWhiteSpace(serverMessage)
            ? $"{failure}: {exception.Message}"
            : $"{failure}: {exception.Message} ({serverMessage})";

        return new DirectoryRequestException(message, resultCode, exception);
    }

    #endregion
}
