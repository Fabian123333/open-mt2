using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterMoveOutPacket : IPacketOut
{
    public byte Header => PacketHeader.CharacterMoveOut;
    public int Size => 25;
    public string Name => nameof(CharacterMoveOutPacket);

    private readonly byte _movementType;
    private readonly byte _arg;
    private readonly byte _rotation;
    private readonly uint _vid;
    private readonly uint _positionX;
    private readonly uint _positionY;
    private readonly uint _time;
    private readonly uint _duration;

    public CharacterMoveOutPacket(
        byte movementType,
        byte arg,
        byte rotation,
        uint vid,
        uint positionX,
        uint positionY,
        uint time,
        uint duration)
    {
        _movementType = movementType;
        _arg = arg;
        _rotation = rotation;
        _vid = vid;
        _positionX = positionX;
        _positionY = positionY;
        _time = time;
        _duration = duration;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt8(_movementType);
        writer.WriteUInt8(_arg);
        writer.WriteUInt8(_rotation);
        writer.WriteUInt32LE(_vid);
        writer.WriteUInt32LE(_positionX);
        writer.WriteUInt32LE(_positionY);
        writer.WriteUInt32LE(_time);
        writer.WriteUInt32LE(_duration);
        writer.WriteUInt8(0);
        return writer.GetMemory();
    }
}
