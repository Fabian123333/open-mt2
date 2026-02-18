using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class EnterGamePacket : IPacketIn<EnterGamePacket>
{
    public byte Header => PacketHeader.EnterGame;
    public int Size => 1;
    public string Name => nameof(EnterGamePacket);

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public EnterGamePacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        Validate();
        return this;
    }

    private void Validate()
    {
        IsValid = true;
        ErrorMessage = null;
    }
}
