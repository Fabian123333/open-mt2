using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterInfoPacket : IPacketOut
{
    public byte Header => PacketHeader.CharacterInfo;
    public int Size => 54;
    public string Name => nameof(CharacterInfoPacket);

    private readonly uint _vid;
    private readonly string _playerName;
    private readonly ushort _part0;
    private readonly ushort _part1;
    private readonly ushort _part2;
    private readonly ushort _part3;
    private readonly byte _empireId;
    private readonly uint _guildId;
    private readonly uint _level;
    private readonly ushort _rankPoints;
    private readonly byte _pkMode;
    private readonly uint _mountId;

    public CharacterInfoPacket(
        uint vid,
        string playerName,
        ushort part0,
        ushort part1,
        ushort part2,
        ushort part3,
        byte empireId,
        uint guildId,
        uint level,
        ushort rankPoints,
        byte pkMode,
        uint mountId)
    {
        _vid = vid;
        _playerName = playerName;
        _part0 = part0;
        _part1 = part1;
        _part2 = part2;
        _part3 = part3;
        _empireId = empireId;
        _guildId = guildId;
        _level = level;
        _rankPoints = rankPoints;
        _pkMode = pkMode;
        _mountId = mountId;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(_vid);
        writer.WriteString(_playerName, 25);
        writer.WriteUInt16LE(_part0);
        writer.WriteUInt16LE(_part1);
        writer.WriteUInt16LE(_part2);
        writer.WriteUInt16LE(_part3);
        writer.WriteUInt8(_empireId);
        writer.WriteUInt32LE(_guildId);
        writer.WriteUInt32LE(_level);
        writer.WriteUInt16LE(_rankPoints);
        writer.WriteUInt8(_pkMode);
        writer.WriteUInt32LE(_mountId);
        return writer.GetMemory();
    }
}
