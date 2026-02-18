using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class GameTimePacket : IPacketOut
{
    public GameTimePacket(uint time)
    {
        Time = time;
    }

    public byte Header => PacketHeader.GameTime;
    public int Size => 5;
    public string Name => nameof(GameTimePacket);

    public uint Time { get; }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(Time);
        return writer.GetMemory();
    }
}
