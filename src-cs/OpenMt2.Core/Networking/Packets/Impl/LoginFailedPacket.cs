using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class LoginFailedPacket : IPacketOut
{
    private readonly string _status;

    public LoginFailedPacket(string status)
    {
        _status = status;
    }

    public byte Header => PacketHeader.LoginFailed;
    public int Size => 10;
    public string Name => nameof(LoginFailedPacket);

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteString(_status, _status.Length + 1);
        return writer.GetMemory();
    }
}
