using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class LoginRequestPacket : IPacketIn<LoginRequestPacket>
{
    private readonly BufferReader _reader = new();

    public byte Header => PacketHeader.LoginRequest;
    public int Size => 66;
    public string Name => nameof(LoginRequestPacket);

    public string Username { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public uint Key { get; private set; }

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public LoginRequestPacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        _reader.SetBuffer(buffer);
        Username = _reader.ReadString(31);
        Password = _reader.ReadString(16);
        Key = _reader.ReadUInt32LE();
        Validate();
        return this;
    }

    private void Validate()
    {
        // Node validator checks required string/number.
        IsValid = true;
        ErrorMessage = null;
    }
}
