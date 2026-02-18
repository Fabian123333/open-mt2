using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class EmpirePacket : IPacketIn<EmpirePacket>, IPacketOut
{
    private readonly BufferReader _reader = new();

    public EmpirePacket(byte empireId)
    {
        EmpireId = empireId;
    }

    public EmpirePacket() { }

    public byte Header => PacketHeader.Empire;
    public int Size => 3;
    public string Name => nameof(EmpirePacket);

    public byte EmpireId { get; private set; }

    public bool IsValid { get; private set; } = true;
    public string? ErrorMessage { get; private set; }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt8(EmpireId);
        writer.WriteUInt8(0);
        return writer.GetMemory();
    }

    public EmpirePacket Unpack(ReadOnlyMemory<byte> buffer)
    {
        _reader.SetBuffer(buffer);
        EmpireId = _reader.ReadUInt8();
        // ignore trailing byte
        Validate();
        return this;
    }

    private void Validate()
    {
        IsValid = true;
        ErrorMessage = null;
    }
}
