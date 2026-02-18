namespace OpenMt2.Core.Networking.Packets;

public interface IPacketHandler<in TPacket>
    where TPacket : IPacket
{
    Task ExecuteAsync(Connection connection, TPacket packet, CancellationToken ct);
}
