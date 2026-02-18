using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class ChatOutPacket : IPacketOut
{
    public byte Header => PacketHeader.ChatOut;
    public int Size { get; }
    public string Name => nameof(ChatOutPacket);

    private readonly byte _messageType;
    private readonly uint _vid;
    private readonly byte _empireId;
    private readonly string _message;

    public ChatOutPacket(byte messageType, uint vid, byte empireId, string message)
    {
        _messageType = messageType;
        _vid = vid;
        _empireId = empireId;
        _message = message ?? string.Empty;

        // Node size: 9 + message.length + 1
        Size = 9 + _message.Length + 1;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt16LE((ushort)Size);
        writer.WriteUInt8(_messageType);
        writer.WriteUInt32LE(_vid);
        writer.WriteUInt8(_empireId);
        writer.WriteString(_message, _message.Length + 1);
        return writer.GetMemory();
    }
}
