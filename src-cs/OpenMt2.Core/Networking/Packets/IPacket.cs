namespace OpenMt2.Core.Networking.Packets;

public interface IPacket
{
    byte Header { get; }
    int Size { get; }
    string Name { get; }
}

public interface IPacketOut : IPacket
{
    ReadOnlyMemory<byte> Pack();
}

public interface IPacketIn<out TSelf> : IPacket
{
    bool IsValid { get; }
    string? ErrorMessage { get; }

    TSelf Unpack(ReadOnlyMemory<byte> buffer);
}
