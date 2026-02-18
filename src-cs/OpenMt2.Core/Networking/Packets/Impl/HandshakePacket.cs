using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class HandshakePacket : IPacketIn<HandshakePacket>, IPacketOut
{
    private readonly BufferReader _reader = new();

    public HandshakePacket(uint id, uint time, uint delta)
    {
        Id = id;
        Time = time;
        Delta = delta;
    }

    public byte Header => PacketHeader.Handshake;
    public int Size => 13;
    public string Name => nameof(HandshakePacket);

    public uint Id { get; private set; }
    public uint Time { get; private set; }
    public uint Delta { get; private set; }

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public HandshakePacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        _reader.SetBuffer(buffer);
        Id = _reader.ReadUInt32LE();
        Time = _reader.ReadUInt32LE();
        Delta = _reader.ReadUInt32LE();
        Validate();
        return this;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(Id);
        writer.WriteUInt32LE(Time);
        writer.WriteUInt32LE(Delta);
        return writer.GetMemory();
    }

    private void Validate()
    {
        // TS validator: required, number, >=0. With uint this is always true.
        IsValid = true;
        ErrorMessage = null;
    }
}
