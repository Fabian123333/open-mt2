using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class SelectCharacterPacket : IPacketIn<SelectCharacterPacket>
{
    private readonly BufferReader _reader = new();

    public byte Header => PacketHeader.SelectCharacter;
    public int Size => 2;
    public string Name => nameof(SelectCharacterPacket);

    public byte Slot { get; private set; }

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public SelectCharacterPacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        _reader.SetBuffer(buffer);
        Slot = _reader.ReadUInt8();
        Validate();
        return this;
    }

    private void Validate()
    {
        IsValid = true;
        ErrorMessage = null;
    }
}
