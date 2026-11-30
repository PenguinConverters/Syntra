using System.Text;

namespace PenguinConverters.Syntra.ActiveDirectory.Ldap;

/// <summary>
/// The answer of a domain controller to an LDAP ping: who it is, which site it serves from, and
/// which site the directory assigns to the address the question came from.
/// </summary>
/// <param name="DnsDomainName">The DNS name of the domain.</param>
/// <param name="DnsHostName">The DNS host name of the domain controller.</param>
/// <param name="DomainControllerSiteName">The site the domain controller belongs to.</param>
/// <param name="ClientSiteName">
/// The site of the client, or <c>null</c> when the address of the client lies in no subnet the
/// directory knows.
/// </param>
public sealed record NetlogonResponse(
    string? DnsDomainName,
    string? DnsHostName,
    string? DomainControllerSiteName,
    string? ClientSiteName)
{
    #region Constants

    /// <summary>
    /// The RootDSE attribute an LDAP ping reads.
    /// </summary>
    public const string AttributeName = "netlogon";

    /// <summary>
    /// The filter pattern of an LDAP ping asking for the extended response; the placeholder takes
    /// the DNS name of the domain.
    /// </summary>
    public const string FilterPattern = @"(&(DnsDomain={0})(NtVer=\06\00\00\00))";

    /// <summary>
    /// The operation code of the extended response.
    /// </summary>
    private const ushort ExtendedResponseOperation = 23;

    /// <summary>
    /// The offset of the first name: behind operation code, reserved field, flags and domain GUID.
    /// </summary>
    private const int NamesOffset = 24;

    /// <summary>
    /// The position of the site of the domain controller among the names.
    /// </summary>
    private const int DomainControllerSiteIndex = 6;

    /// <summary>
    /// The position of the site of the client among the names.
    /// </summary>
    private const int ClientSiteIndex = 7;

    /// <summary>
    /// The number of names the extended response carries.
    /// </summary>
    private const int NameCount = 8;

    /// <summary>
    /// The largest number of compression pointers followed while reading one name.
    /// </summary>
    private const int MaximumPointers = 16;

    #endregion

    #region Methods

    /// <summary>
    /// Reads the extended response of an LDAP ping.
    /// </summary>
    /// <param name="value">The value of the <c>netlogon</c> attribute.</param>
    /// <param name="response">The response, or <c>null</c> when the value is not an extended response.</param>
    /// <returns><c>true</c> when the value was read.</returns>
    public static bool TryParse(byte[]? value, out NetlogonResponse? response)
    {
        response = null;

        if (value is null
            || value.Length <= NamesOffset
            || BitConverter.ToUInt16(value, 0) != ExtendedResponseOperation)
        {
            return false;
        }

        string?[] names = new string?[NameCount];
        int offset = NamesOffset;

        for (int index = 0; index < NameCount; index++)
        {
            if (!TryReadName(value, ref offset, out names[index]))
            {
                return false;
            }
        }

        response = new NetlogonResponse(names[1], names[2], names[DomainControllerSiteIndex], names[ClientSiteIndex]);

        return true;
    }

    /// <summary>
    /// Reads one name in the compressed form of the domain name system.
    /// </summary>
    /// <param name="value">The response.</param>
    /// <param name="offset">The offset of the name; moved behind it.</param>
    /// <param name="name">The name, or <c>null</c> when it is empty.</param>
    /// <returns><c>true</c> when the name was read.</returns>
    private static bool TryReadName(byte[] value, ref int offset, out string? name)
    {
        StringBuilder builder = new StringBuilder();
        int position = offset;
        int pointers = 0;
        bool jumped = false;
        name = null;

        while (true)
        {
            if (position >= value.Length)
            {
                return false;
            }

            int length = value[position];

            if ((length & 0xC0) == 0xC0)
            {
                if (position + 1 >= value.Length || ++pointers > MaximumPointers)
                {
                    return false;
                }

                if (!jumped)
                {
                    offset = position + 2;
                    jumped = true;
                }

                position = ((length & 0x3F) << 8) | value[position + 1];
                continue;
            }

            position++;

            if (length == 0)
            {
                break;
            }

            if (position + length > value.Length)
            {
                return false;
            }

            if (builder.Length > 0)
            {
                builder.Append('.');
            }

            builder.Append(Encoding.UTF8.GetString(value, position, length));
            position += length;
        }

        if (!jumped)
        {
            offset = position;
        }

        name = builder.Length > 0 ? builder.ToString() : null;

        return true;
    }

    #endregion
}
