namespace OpenMt2.Core.Networking.Packets.Routes;

public interface IPacketRoute
{
    int Size { get; }

    Task DispatchAsync(Connection connection, ReadOnlyMemory<byte> packetBytes, IServiceProvider services, CancellationToken ct);
}
