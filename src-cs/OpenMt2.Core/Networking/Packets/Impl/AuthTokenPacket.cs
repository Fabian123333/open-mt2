using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class AuthTokenPacket : IPacketIn<AuthTokenPacket>
{
    private readonly BufferReader _reader = new();

    public byte Header => PacketHeader.Token;
    public int Size => 52;
    public string Name => nameof(AuthTokenPacket);

    public string Username { get; private set; } = string.Empty;
    public uint Key { get; private set; }
    public uint[] XteaKeys { get; private set; } = new uint[4];

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public AuthTokenPacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        _reader.SetBuffer(buffer);
        Username = _reader.ReadString(31);
        Key = _reader.ReadUInt32LE();
        XteaKeys =
        [
            _reader.ReadUInt32LE(),
            _reader.ReadUInt32LE(),
            _reader.ReadUInt32LE(),
            _reader.ReadUInt32LE(),
        ];
        Validate();
        return this;
    }

    private void Validate()
    {
        IsValid = true;
        ErrorMessage = null;
    }
}
