using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterDetailsPacket : IPacketOut
{
    public CharacterDetailsPacket(
        uint vid,
        ushort playerClass,
        string playerName,
        uint positionX,
        uint positionY,
        uint positionZ,
        byte empireId,
        byte skillGroup
    )
    {
        Vid = vid;
        PlayerClass = playerClass;
        PlayerName = playerName;
        PositionX = positionX;
        PositionY = positionY;
        PositionZ = positionZ;
        EmpireId = empireId;
        SkillGroup = skillGroup;
    }

    public byte Header => PacketHeader.CharacterDetails;
    public int Size => 46;
    public string Name => nameof(CharacterDetailsPacket);

    public uint Vid { get; }
    public ushort PlayerClass { get; }
    public string PlayerName { get; }
    public uint PositionX { get; }
    public uint PositionY { get; }
    public uint PositionZ { get; }
    public byte EmpireId { get; }
    public byte SkillGroup { get; }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(Vid);
        writer.WriteUInt16LE(PlayerClass);
        writer.WriteString(PlayerName, 25);
        writer.WriteUInt32LE(PositionX);
        writer.WriteUInt32LE(PositionY);
        writer.WriteUInt32LE(PositionZ);
        writer.WriteUInt8(EmpireId);
        writer.WriteUInt8(SkillGroup);
        return writer.GetMemory();
    }
}
