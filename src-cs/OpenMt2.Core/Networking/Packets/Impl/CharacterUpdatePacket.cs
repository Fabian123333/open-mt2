using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterUpdatePacket : IPacketOut
{
    public byte Header => PacketHeader.CharacterUpdate;
    public int Size => 35;
    public string Name => nameof(CharacterUpdatePacket);

    private readonly uint _vid;
    private readonly ushort _part0;
    private readonly ushort _part1;
    private readonly ushort _part2;
    private readonly ushort _part3;
    private readonly byte _moveSpeed;
    private readonly byte _attackSpeed;
    private readonly byte _state;
    private readonly uint _affect0;
    private readonly uint _affect1;
    private readonly uint _guildId;
    private readonly ushort _rankPoints;
    private readonly byte _pkMode;
    private readonly uint _mountVnum;

    public CharacterUpdatePacket(
        uint vid,
        ushort part0,
        ushort part1,
        ushort part2,
        ushort part3,
        byte moveSpeed,
        byte attackSpeed,
        byte state,
        uint affect0,
        uint affect1,
        uint guildId,
        ushort rankPoints,
        byte pkMode,
        uint mountVnum)
    {
        _vid = vid;
        _part0 = part0;
        _part1 = part1;
        _part2 = part2;
        _part3 = part3;
        _moveSpeed = moveSpeed;
        _attackSpeed = attackSpeed;
        _state = state;
        _affect0 = affect0;
        _affect1 = affect1;
        _guildId = guildId;
        _rankPoints = rankPoints;
        _pkMode = pkMode;
        _mountVnum = mountVnum;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(_vid);
        writer.WriteUInt16LE(_part0);
        writer.WriteUInt16LE(_part1);
        writer.WriteUInt16LE(_part2);
        writer.WriteUInt16LE(_part3);
        writer.WriteUInt8(_moveSpeed);
        writer.WriteUInt8(_attackSpeed);
        writer.WriteUInt8(_state);
        writer.WriteUInt32LE(_affect0);
        writer.WriteUInt32LE(_affect1);
        writer.WriteUInt32LE(_guildId);
        writer.WriteUInt16LE(_rankPoints);
        writer.WriteUInt8(_pkMode);
        writer.WriteUInt32LE(_mountVnum);
        return writer.GetMemory();
    }
}
