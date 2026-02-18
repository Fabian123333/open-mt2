using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterMovePacket : IPacketIn<CharacterMovePacket>
{
    private readonly BufferReader _reader = new();

    public byte Header => PacketHeader.CharacterMove;
    public int Size => 17;
    public string Name => nameof(CharacterMovePacket);

    public byte MovementType { get; private set; }
    public byte Arg { get; private set; }
    public byte Rotation { get; private set; }
    public uint PositionX { get; private set; }
    public uint PositionY { get; private set; }
    public uint Time { get; private set; }

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public CharacterMovePacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        try
        {
            _reader.SetBuffer(buffer);
            MovementType = _reader.ReadUInt8();
            Arg = _reader.ReadUInt8();
            Rotation = _reader.ReadUInt8();
            PositionX = _reader.ReadUInt32LE();
            PositionY = _reader.ReadUInt32LE();
            Time = _reader.ReadUInt32LE();

            IsValid = true;
            ErrorMessage = null;
        }
        catch (Exception ex)
        {
            IsValid = false;
            ErrorMessage = ex.Message;
        }

        return this;
    }
}
