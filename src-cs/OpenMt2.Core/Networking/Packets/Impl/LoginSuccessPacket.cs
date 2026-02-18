using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class LoginSuccessPacket : IPacketOut
{
    private readonly uint _key;
    private readonly byte _result;

    public LoginSuccessPacket(uint key, byte result)
    {
        _key = key;
        _result = result;
    }

    public byte Header => PacketHeader.LoginSuccess;
    public int Size => 6;
    public string Name => nameof(LoginSuccessPacket);

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(_key);
        writer.WriteUInt8(_result);
        return writer.GetMemory();
    }
}
