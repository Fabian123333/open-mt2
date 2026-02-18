using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class ChannelPacket : IPacketOut
{
    public ChannelPacket(byte channel)
    {
        Channel = channel;
    }

    public byte Header => PacketHeader.Channel;
    public int Size => 2;
    public string Name => nameof(ChannelPacket);

    public byte Channel { get; }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt8(Channel);
        return writer.GetMemory();
    }
}
