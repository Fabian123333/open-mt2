using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class ConnectionStatePacket : IPacketOut
{
    private readonly ConnectionState _state;

    public ConnectionStatePacket(ConnectionState state)
    {
        _state = state;
    }

    public byte Header => PacketHeader.ConnectionState;
    public int Size => 2;
    public string Name => nameof(ConnectionStatePacket);

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt8((byte)_state);
        return writer.GetMemory();
    }
}
