using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class ItemPacket : IPacketOut
{
    public byte Header => PacketHeader.Item;
    public int Size => 54;
    public string Name => nameof(ItemPacket);

    private readonly byte _window;
    private readonly ushort _position;
    private readonly uint _id;
    private readonly byte _count;

    public ItemPacket(byte window, ushort position, uint id, byte count)
    {
        _window = window;
        _position = position;
        _id = id;
        _count = count;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt8(_window);
        writer.WriteUInt16LE(_position);
        writer.WriteUInt32LE(_id);
        writer.WriteUInt8(_count);

        // Node constructor currently resets these fields to 0 regardless of input.
        writer.WriteUInt32LE(0); // flags
        writer.WriteUInt32LE(0); // antiFlags
        writer.WriteUInt32LE(0); // highlight

        // sockets (3 * uint32)
        writer.WriteUInt32LE(0);
        writer.WriteUInt32LE(0);
        writer.WriteUInt32LE(0);

        // bonuses (7 * (uint8 + uint16))
        for (var i = 0; i < 7; i++)
        {
            writer.WriteUInt8(0);
            writer.WriteUInt16LE(0);
        }

        return writer.GetMemory();
    }
}
