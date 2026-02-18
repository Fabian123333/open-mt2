using Microsoft.Extensions.DependencyInjection;
using OpenMt2.Core.Networking.Packets;

namespace OpenMt2.Core.Networking.Packets.Routes;

public sealed class PacketRoute<TPacket, THandler> : IPacketRoute
    where TPacket : class, IPacketIn<TPacket>
    where THandler : class, IPacketHandler<TPacket>
{
    private readonly Func<TPacket> _packetFactory;

    public PacketRoute(int size, Func<TPacket> packetFactory)
    {
        Size = size;
        _packetFactory = packetFactory;
    }

    public int Size { get; }

    public async Task DispatchAsync(Connection connection, ReadOnlyMemory<byte> packetBytes, IServiceProvider services, CancellationToken ct)
    {
        var packet = _packetFactory().Unpack(packetBytes);
        var handler = services.GetRequiredService<THandler>();
        await handler.ExecuteAsync(connection, packet, ct);
    }
}
