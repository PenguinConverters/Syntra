using System.Buffers.Binary;
using System.DirectoryServices.Protocols;

namespace PenguinConverters.Syntra.ActiveDirectory.Security;

/// <summary>
/// The security descriptor of an Active Directory object, read from the self-relative binary form
/// the directory returns for <c>nTSecurityDescriptor</c> and for every other attribute of
/// security descriptor syntax, such as <c>msDS-AllowedToActOnBehalfOfOtherIdentity</c>.
/// </summary>
/// <remarks>
/// The binary form is read against its wire format rather than through
/// <c>System.Security.AccessControl.RawSecurityDescriptor</c>, which rests on the Windows-only
/// <c>SecurityIdentifier</c> and would throw on Linux hosts. The owner, the group and the
/// discretionary access control list are read; the system access control list is not, since the
/// directory returns it only to holders of the security privilege.
/// </remarks>
public sealed class SecurityDescriptor
{
    #region Constants

    /// <summary>
    /// The attribute holding the security descriptor of every directory object.
    /// </summary>
    public const string AttributeName = "nTSecurityDescriptor";

    /// <summary>
    /// The attribute syntax of an attribute holding a security descriptor.
    /// </summary>
    public const string AttributeSyntax = "2.5.5.15";

    /// <summary>
    /// The parts of <c>nTSecurityDescriptor</c> any account that may read the object is given:
    /// owner, group and discretionary access control list. Requesting the system access control
    /// list as well makes the directory withhold the whole attribute from an account without the
    /// security privilege.
    /// </summary>
    public const SecurityMasks ReadableParts = SecurityMasks.Owner | SecurityMasks.Group | SecurityMasks.Dacl;

    /// <summary>
    /// The control flag stating that a discretionary access control list is present.
    /// </summary>
    public const ushort DaclPresentFlag = 0x0004;

    /// <summary>
    /// The control flag stating that the discretionary access control list takes nothing from the objects above.
    /// </summary>
    public const ushort DaclProtectedFlag = 0x1000;

    /// <summary>
    /// The length of the self-relative security descriptor header.
    /// </summary>
    private const int HeaderLength = 20;

    /// <summary>
    /// The length of an access control list header.
    /// </summary>
    private const int AclHeaderLength = 8;

    /// <summary>
    /// The length of an access control entry header.
    /// </summary>
    private const int AceHeaderLength = 4;

    /// <summary>
    /// The length of a SID before its sub-authorities.
    /// </summary>
    private const int SidHeaderLength = 8;

    /// <summary>
    /// The length of a GUID.
    /// </summary>
    private const int GuidLength = 16;

    /// <summary>
    /// The object ACE flag stating that the object type GUID is present.
    /// </summary>
    private const uint ObjectTypePresentFlag = 0x1;

    /// <summary>
    /// The object ACE flag stating that the inherited object type GUID is present.
    /// </summary>
    private const uint InheritedObjectTypePresentFlag = 0x2;

    /// <summary>
    /// The ACE type granting rights.
    /// </summary>
    private const byte AccessAllowedType = 0x00;

    /// <summary>
    /// The ACE type denying rights.
    /// </summary>
    private const byte AccessDeniedType = 0x01;

    /// <summary>
    /// The ACE type granting rights limited to an object type or inherited by a class.
    /// </summary>
    private const byte AccessAllowedObjectType = 0x05;

    /// <summary>
    /// The ACE type denying rights limited to an object type or inherited by a class.
    /// </summary>
    private const byte AccessDeniedObjectType = 0x06;

    /// <summary>
    /// The ACE type granting rights under a condition.
    /// </summary>
    private const byte AccessAllowedCallbackType = 0x09;

    /// <summary>
    /// The ACE type denying rights under a condition.
    /// </summary>
    private const byte AccessDeniedCallbackType = 0x0A;

    /// <summary>
    /// The ACE type granting rights limited to an object type, under a condition.
    /// </summary>
    private const byte AccessAllowedCallbackObjectType = 0x0B;

    /// <summary>
    /// The ACE type denying rights limited to an object type, under a condition.
    /// </summary>
    private const byte AccessDeniedCallbackObjectType = 0x0C;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SecurityDescriptor"/> class.
    /// </summary>
    /// <param name="ownerSid">The owner, or <c>null</c> when the descriptor names none.</param>
    /// <param name="groupSid">The primary group, or <c>null</c> when the descriptor names none.</param>
    /// <param name="control">The control flags.</param>
    /// <param name="entries">The entries of the discretionary access control list, in order.</param>
    public SecurityDescriptor(string? ownerSid, string? groupSid, ushort control, IReadOnlyList<AccessControlEntry> entries)
    {
        OwnerSid = ownerSid;
        GroupSid = groupSid;
        Control = control;
        Entries = entries ?? throw new ArgumentNullException(nameof(entries));
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the owner of the object, or <c>null</c> when the descriptor names none.
    /// </summary>
    public string? OwnerSid { get; }

    /// <summary>
    /// Gets the primary group of the object, or <c>null</c> when the descriptor names none.
    /// </summary>
    public string? GroupSid { get; }

    /// <summary>
    /// Gets the control flags.
    /// </summary>
    public ushort Control { get; }

    /// <summary>
    /// Gets a value indicating whether the discretionary access control list takes nothing from
    /// the objects above.
    /// </summary>
    public bool IsDaclProtected => (Control & DaclProtectedFlag) != 0;

    /// <summary>
    /// Gets the entries of the discretionary access control list in the order the descriptor
    /// holds them. Entries that neither grant nor deny access are not included.
    /// </summary>
    public IReadOnlyList<AccessControlEntry> Entries { get; }

    #endregion

    #region Methods

    /// <summary>
    /// Returns the security descriptor flags a search requesting the given attributes sends:
    /// <paramref name="parts"/> when <c>nTSecurityDescriptor</c> is among them, and none otherwise.
    /// </summary>
    /// <param name="attributes">The requested attributes; an attribute may carry options such as <c>;range=</c>.</param>
    /// <param name="parts">The parts of the security descriptor to request.</param>
    /// <returns>The flags to send.</returns>
    public static SecurityMasks GetSearchFlags(IEnumerable<string>? attributes, SecurityMasks parts = ReadableParts)
    {
        if (attributes is null)
        {
            return SecurityMasks.None;
        }

        foreach (string attribute in attributes)
        {
            int option = attribute.IndexOf(';', StringComparison.Ordinal);
            string name = option < 0 ? attribute : attribute[..option];

            if (string.Equals(name, AttributeName, StringComparison.OrdinalIgnoreCase))
            {
                return parts;
            }
        }

        return SecurityMasks.None;
    }

    /// <summary>
    /// Reads a security descriptor from its self-relative binary form.
    /// </summary>
    /// <param name="bytes">The binary form.</param>
    /// <returns>The security descriptor.</returns>
    /// <exception cref="FormatException">Thrown when the bytes are not a well-formed security descriptor.</exception>
    public static SecurityDescriptor Parse(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < HeaderLength)
        {
            throw new FormatException("A security descriptor is at least 20 bytes long.");
        }

        ushort control = BinaryPrimitives.ReadUInt16LittleEndian(bytes[2..]);
        int ownerOffset = ReadOffset(bytes, 4);
        int groupOffset = ReadOffset(bytes, 8);
        int daclOffset = ReadOffset(bytes, 16);

        string? owner = ownerOffset == 0 ? null : ReadSid(bytes, ownerOffset);
        string? group = groupOffset == 0 ? null : ReadSid(bytes, groupOffset);

        List<AccessControlEntry> entries = (control & DaclPresentFlag) != 0 && daclOffset != 0
            ? ReadAcl(bytes, daclOffset)
            : [];

        return new SecurityDescriptor(owner, group, control, entries);
    }

    /// <summary>
    /// Returns the rights the descriptor gives, one per trustee, grant or denial, right, object
    /// type, inherited object type and inheritance: the owner first, then every right of every
    /// entry in the order of the list.
    /// </summary>
    /// <remarks>
    /// An access mask is split into its rights, one per bit; a mask holding every standard and
    /// directory right is reported once as <see cref="Permission.GenericAllRight"/>. A right that
    /// two entries give alike is reported once, as set on the object when one of them is.
    /// </remarks>
    /// <param name="includeInherited">
    /// <c>true</c> to include the rights inherited from the objects above; <c>false</c> for the
    /// rights set on the object itself, which is where a delegation is made.
    /// </param>
    /// <returns>The rights.</returns>
    public IReadOnlyList<Permission> GetPermissions(bool includeInherited = false)
    {
        Dictionary<(string, AccessControlType, string, Guid, Guid, SecurityInheritance), int> positions = [];
        List<Permission> permissions = [];

        if (OwnerSid is not null)
        {
            Add(new Permission(
                OwnerSid, AccessControlType.Allow, Permission.OwnerRight, Guid.Empty, Guid.Empty, SecurityInheritance.None, false));
        }

        foreach (AccessControlEntry entry in Entries)
        {
            if (entry.IsInherited && !includeInherited)
            {
                continue;
            }

            foreach (string right in GetRightNames(entry.Rights))
            {
                Add(new Permission(
                    entry.TrusteeSid, entry.Type, right, entry.ObjectType, entry.InheritedObjectType, entry.Inheritance, entry.IsInherited));
            }
        }

        return permissions;

        void Add(Permission permission)
        {
            (string, AccessControlType, string, Guid, Guid, SecurityInheritance) key = (
                permission.TrusteeSid, permission.Type, permission.Right,
                permission.ObjectType, permission.InheritedObjectType, permission.Inheritance);

            if (!positions.TryGetValue(key, out int position))
            {
                positions[key] = permissions.Count;
                permissions.Add(permission);
            }
            else if (permissions[position].IsInherited && !permission.IsInherited)
            {
                permissions[position] = permission;
            }
        }
    }

    /// <summary>
    /// Splits an access mask into the names of its rights, one per bit, reporting a mask that
    /// holds every standard and directory right once as <see cref="Permission.GenericAllRight"/>.
    /// </summary>
    /// <param name="rights">The access mask.</param>
    /// <returns>The names of the rights, from the lowest bit up.</returns>
    public static IEnumerable<string> GetRightNames(DirectoryRights rights)
    {
        uint remaining = (uint)rights;

        if ((rights & DirectoryRights.GenericAll) == DirectoryRights.GenericAll)
        {
            yield return Permission.GenericAllRight;

            remaining &= ~(uint)DirectoryRights.GenericAll;
        }

        for (int bit = 0; bit < 32; bit++)
        {
            uint flag = 1u << bit;

            if ((remaining & flag) != 0)
            {
                yield return ((DirectoryRights)flag).ToString();
            }
        }
    }

    /// <summary>
    /// Reads the entries of an access control list that grant or deny access.
    /// </summary>
    /// <param name="bytes">The security descriptor.</param>
    /// <param name="offset">The offset of the list.</param>
    /// <returns>The entries, in order.</returns>
    /// <exception cref="FormatException">Thrown when the list or an entry overruns the descriptor.</exception>
    private static List<AccessControlEntry> ReadAcl(ReadOnlySpan<byte> bytes, int offset)
    {
        if (offset + AclHeaderLength > bytes.Length)
        {
            throw new FormatException("The access control list lies outside the security descriptor.");
        }

        int count = BinaryPrimitives.ReadUInt16LittleEndian(bytes[(offset + 4)..]);
        List<AccessControlEntry> entries = new List<AccessControlEntry>(count);
        int position = offset + AclHeaderLength;

        for (int index = 0; index < count; index++)
        {
            if (position + AceHeaderLength > bytes.Length)
            {
                throw new FormatException("An access control entry lies outside the security descriptor.");
            }

            byte type = bytes[position];
            byte flags = bytes[position + 1];
            int size = BinaryPrimitives.ReadUInt16LittleEndian(bytes[(position + 2)..]);

            if (size < AceHeaderLength || position + size > bytes.Length)
            {
                throw new FormatException("An access control entry has a size that does not fit the security descriptor.");
            }

            AccessControlEntry? entry = ReadAce(bytes.Slice(position, size), type, flags);

            if (entry is not null)
            {
                entries.Add(entry);
            }

            position += size;
        }

        return entries;
    }

    /// <summary>
    /// Reads one access control entry that grants or denies access.
    /// </summary>
    /// <param name="ace">The entry, from its header to its end.</param>
    /// <param name="type">The ACE type.</param>
    /// <param name="flags">The ACE flags.</param>
    /// <returns>The entry, or <c>null</c> for a type that neither grants nor denies access.</returns>
    /// <exception cref="FormatException">Thrown when the entry is shorter than its type requires.</exception>
    private static AccessControlEntry? ReadAce(ReadOnlySpan<byte> ace, byte type, byte flags)
    {
        AccessControlType access;
        bool isObject;

        switch (type)
        {
            case AccessAllowedType or AccessAllowedCallbackType:
                (access, isObject) = (AccessControlType.Allow, false);
                break;

            case AccessDeniedType or AccessDeniedCallbackType:
                (access, isObject) = (AccessControlType.Deny, false);
                break;

            case AccessAllowedObjectType or AccessAllowedCallbackObjectType:
                (access, isObject) = (AccessControlType.Allow, true);
                break;

            case AccessDeniedObjectType or AccessDeniedCallbackObjectType:
                (access, isObject) = (AccessControlType.Deny, true);
                break;

            default:
                return null;
        }

        if (ace.Length < AceHeaderLength + 4)
        {
            throw new FormatException("An access control entry ends before its access mask.");
        }

        DirectoryRights rights = (DirectoryRights)BinaryPrimitives.ReadUInt32LittleEndian(ace[AceHeaderLength..]);
        int position = AceHeaderLength + 4;
        Guid objectType = Guid.Empty;
        Guid inheritedObjectType = Guid.Empty;

        if (isObject)
        {
            if (ace.Length < position + 4)
            {
                throw new FormatException("An object access control entry ends before its flags.");
            }

            uint objectFlags = BinaryPrimitives.ReadUInt32LittleEndian(ace[position..]);
            position += 4;

            if ((objectFlags & ObjectTypePresentFlag) != 0)
            {
                objectType = ReadGuid(ace, ref position);
            }

            if ((objectFlags & InheritedObjectTypePresentFlag) != 0)
            {
                inheritedObjectType = ReadGuid(ace, ref position);
            }
        }

        string trustee = ReadSid(ace, position);

        return new AccessControlEntry(access, rights, trustee, objectType, inheritedObjectType, flags);
    }

    /// <summary>
    /// Reads a GUID and advances past it.
    /// </summary>
    /// <param name="bytes">The buffer.</param>
    /// <param name="position">The offset of the GUID; advanced past it.</param>
    /// <returns>The GUID.</returns>
    /// <exception cref="FormatException">Thrown when the buffer ends before the GUID does.</exception>
    private static Guid ReadGuid(ReadOnlySpan<byte> bytes, ref int position)
    {
        if (bytes.Length < position + GuidLength)
        {
            throw new FormatException("An object access control entry ends before its GUID.");
        }

        Guid guid = new Guid(bytes.Slice(position, GuidLength));
        position += GuidLength;

        return guid;
    }

    /// <summary>
    /// Reads a SID.
    /// </summary>
    /// <param name="bytes">The buffer.</param>
    /// <param name="offset">The offset of the SID.</param>
    /// <returns>The SID as <c>S-1-â€¦</c> text.</returns>
    /// <exception cref="FormatException">Thrown when the SID is malformed or overruns the buffer.</exception>
    private static string ReadSid(ReadOnlySpan<byte> bytes, int offset)
    {
        if (offset < 0 || offset + SidHeaderLength > bytes.Length)
        {
            throw new FormatException("A SID lies outside the security descriptor.");
        }

        int length = SidHeaderLength + (bytes[offset + 1] * 4);

        if (offset + length > bytes.Length)
        {
            throw new FormatException("A SID overruns the security descriptor.");
        }

        try
        {
            return SchemaProvider.SidToString(bytes.Slice(offset, length));
        }
        catch (ArgumentException exception)
        {
            throw new FormatException($"A SID of the security descriptor is malformed: {exception.Message}", exception);
        }
    }

    /// <summary>
    /// Reads an offset of the security descriptor header.
    /// </summary>
    /// <param name="bytes">The security descriptor.</param>
    /// <param name="position">The position of the offset in the header.</param>
    /// <returns>The offset; <c>0</c> when the part is absent.</returns>
    /// <exception cref="FormatException">Thrown when the offset points outside the descriptor.</exception>
    private static int ReadOffset(ReadOnlySpan<byte> bytes, int position)
    {
        uint offset = BinaryPrimitives.ReadUInt32LittleEndian(bytes[position..]);

        if (offset >= (uint)bytes.Length)
        {
            throw new FormatException("An offset of the security descriptor points outside it.");
        }

        return (int)offset;
    }

    #endregion
}
