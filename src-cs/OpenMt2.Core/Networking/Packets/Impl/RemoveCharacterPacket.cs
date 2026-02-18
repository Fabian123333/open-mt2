using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class RemoveCharacterPacket : IPacketOut
{
    public byte Header => PacketHeader.CharacterRemove;
    public int Size => 5;
    public string Name => nameof(RemoveCharacterPacket);

    private readonly uint _vid;

    public RemoveCharacterPacket(uint vid)
    {
        _vid = vid;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(_vid);
        return writer.GetMemory();
    }
}
