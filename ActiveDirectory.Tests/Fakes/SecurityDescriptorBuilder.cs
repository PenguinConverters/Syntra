using System.Buffers.Binary;
using PenguinConverters.Syntra.ActiveDirectory.Security;

namespace PenguinConverters.Syntra.ActiveDirectory.Tests.Fakes;

/// <summary>
/// Builds the self-relative binary form of a security descriptor, as the directory returns it for
/// <c>nTSecurityDescriptor</c>, from an owner, a group and access control entries.
/// </summary>
public sealed class SecurityDescriptorBuilder
{
    #region Constants

    /// <summary>
    /// The control flags of a self-relative descriptor with a discretionary access control list.
    /// </summary>
    private const ushort SelfRelativeWithDacl = 0x8004;

    #endregion

    #region Fields

    private readonly List<byte[]> _entries = [];
    private string? _owner;
    private string? _group;
    private ushort _control = SelfRelativeWithDacl;

    #endregion

    #region Methods

    /// <summary>
    /// Sets the owner.
    /// </summary>
    /// <param name="sid">The owner as <c>S-1-…</c> text.</param>
    /// <returns>This builder for chaining.</returns>
    public SecurityDescriptorBuilder Owner(string sid)
    {
        _owner = sid;

        return this;
    }

    /// <summary>
    /// Sets the primary group.
    /// </summary>
    /// <param name="sid">The group as <c>S-1-…</c> text.</param>
    /// <returns>This builder for chaining.</returns>
    public SecurityDescriptorBuilder Group(string sid)
    {
        _group = sid;

        return this;
    }

    /// <summary>
    /// Marks the discretionary access control list as taking nothing from the objects above.
    /// </summary>
    /// <returns>This builder for chaining.</returns>
    public SecurityDescriptorBuilder Protect()
    {
        _control |= SecurityDescriptor.DaclProtectedFlag;

        return this;
    }

    /// <summary>
    /// Adds an entry granting or denying rights without object types.
    /// </summary>
    /// <param name="type">Whether the rights are granted or denied.</param>
    /// <param name="rights">The access mask.</param>
    /// <param name="sid">The trustee as <c>S-1-…</c> text.</param>
    /// <param name="flags">The ACE flags.</param>
    /// <returns>This builder for chaining.</returns>
    public SecurityDescriptorBuilder Add(AccessControlType type, DirectoryRights rights, string sid, byte flags = 0)
    {
        byte[] trustee = SchemaProvider.EncoderObjectSID(sid);
        byte[] entry = new byte[8 + trustee.Length];

        entry[0] = type == AccessControlType.Allow ? (byte)0x00 : (byte)0x01;
        entry[1] = flags;
        BinaryPrimitives.WriteUInt16LittleEndian(entry.AsSpan(2), (ushort)entry.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(entry.AsSpan(4), (uint)rights);
        trustee.CopyTo(entry, 8);

        _entries.Add(entry);

        return this;
    }

    /// <summary>
    /// Adds an entry granting or denying rights limited by object types.
    /// </summary>
    /// <param name="type">Whether the rights are granted or denied.</param>
    /// <param name="rights">The access mask.</param>
    /// <param name="sid">The trustee as <c>S-1-…</c> text.</param>
    /// <param name="objectType">The object type, or <see cref="Guid.Empty"/> for none.</param>
    /// <param name="inheritedObjectType">The inherited object type, or <see cref="Guid.Empty"/> for none.</param>
    /// <param name="flags">The ACE flags.</param>
    /// <returns>This builder for chaining.</returns>
    public SecurityDescriptorBuilder AddObject(
        AccessControlType type, DirectoryRights rights, string sid, Guid objectType, Guid inheritedObjectType, byte flags = 0)
    {
        byte[] trustee = SchemaProvider.EncoderObjectSID(sid);
        List<byte> entry = [type == AccessControlType.Allow ? (byte)0x05 : (byte)0x06, flags, 0, 0];
        uint objectFlags = (objectType != Guid.Empty ? 1u : 0u) | (inheritedObjectType != Guid.Empty ? 2u : 0u);

        entry.AddRange(BitConverter.GetBytes((uint)rights));
        entry.AddRange(BitConverter.GetBytes(objectFlags));

        if (objectType != Guid.Empty)
        {
            entry.AddRange(objectType.ToByteArray());
        }

        if (inheritedObjectType != Guid.Empty)
        {
            entry.AddRange(inheritedObjectType.ToByteArray());
        }

        entry.AddRange(trustee);

        byte[] bytes = entry.ToArray();
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(2), (ushort)bytes.Length);

        _entries.Add(bytes);

        return this;
    }

    /// <summary>
    /// Builds the binary form: header, owner, group, then the discretionary access control list.
    /// </summary>
    /// <returns>The self-relative security descriptor.</returns>
    public byte[] Build()
    {
        byte[] owner = _owner is null ? [] : SchemaProvider.EncoderObjectSID(_owner);
        byte[] group = _group is null ? [] : SchemaProvider.EncoderObjectSID(_group);
        int aclLength = 8 + _entries.Sum(entry => entry.Length);

        byte[] descriptor = new byte[20 + owner.Length + group.Length + aclLength];
        int ownerOffset = 20;
        int groupOffset = ownerOffset + owner.Length;
        int daclOffset = groupOffset + group.Length;

        descriptor[0] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(descriptor.AsSpan(2), _control);
        BinaryPrimitives.WriteUInt32LittleEndian(descriptor.AsSpan(4), owner.Length == 0 ? 0u : (uint)ownerOffset);
        BinaryPrimitives.WriteUInt32LittleEndian(descriptor.AsSpan(8), group.Length == 0 ? 0u : (uint)groupOffset);
        BinaryPrimitives.WriteUInt32LittleEndian(descriptor.AsSpan(16), (uint)daclOffset);

        owner.CopyTo(descriptor, ownerOffset);
        group.CopyTo(descriptor, groupOffset);

        descriptor[daclOffset] = 4;
        BinaryPrimitives.WriteUInt16LittleEndian(descriptor.AsSpan(daclOffset + 2), (ushort)aclLength);
        BinaryPrimitives.WriteUInt16LittleEndian(descriptor.AsSpan(daclOffset + 4), (ushort)_entries.Count);

        int position = daclOffset + 8;

        foreach (byte[] entry in _entries)
        {
            entry.CopyTo(descriptor, position);
            position += entry.Length;
        }

        return descriptor;
    }

    #endregion
}
