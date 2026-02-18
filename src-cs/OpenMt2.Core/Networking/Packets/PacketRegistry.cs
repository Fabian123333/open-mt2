using OpenMt2.Core.Networking.Packets.Routes;

namespace OpenMt2.Core.Networking.Packets;

public sealed class PacketRegistry
{
    private readonly Dictionary<byte, IPacketRoute> _routes = new();

    public void Register(byte header, IPacketRoute route) => _routes[header] = route;

    public bool TryGet(byte header, out IPacketRoute route) => _routes.TryGetValue(header, out route!);
}
