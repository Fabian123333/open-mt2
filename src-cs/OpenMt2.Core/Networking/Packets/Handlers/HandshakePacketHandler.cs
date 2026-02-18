using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking.Packets.Impl;

namespace OpenMt2.Core.Networking.Packets.Handlers;

public sealed class HandshakePacketHandler : IPacketHandler<HandshakePacket>
{
    private readonly ILogger<HandshakePacketHandler> _logger;

    public HandshakePacketHandler(ILogger<HandshakePacketHandler> logger)
    {
        _logger = logger;
    }

    public async Task ExecuteAsync(Connection connection, HandshakePacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[HandshakePacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
            connection.Close();
            return;
        }

        var last = connection.LastHandshake;
        if (last is null || packet.Id != last.Id)
        {
            _logger.LogInformation("[HANDSHAKE] A different package was received than the one sent..");
            _logger.LogInformation("[HANDSHAKE] Send close connection..");
            connection.Close();
            return;
        }

        var currentTime = MonotonicClock.NowMs;
        var delta = currentTime - (packet.Time + packet.Delta);
        var isSynchEnough = delta >= 0 && delta <= 500;

        if (isSynchEnough)
        {
            _logger.LogInformation(
                "[HANDSHAKE] Server and client is synchronized enough with delta: {Delta} ms",
                (int)delta
            );
            await connection.OnHandshakeSuccessAsync(ct);
            return;
        }

        _logger.LogInformation(
            "[HANDSHAKE] Is not synchronized enough: {Delta} ms, sending handshake again..",
            (int)delta
        );

        var newDelta = (currentTime - packet.Time) / 2.0;

        if (newDelta < 0)
        {
            _logger.LogInformation(
                "[HANDSHAKE] Is too low {Delta}, calculating new delta using this value: {LastTime}",
                (int)delta,
                last.Time
            );
            newDelta = (currentTime - last.Time) / 2.0;
        }

        var handshake = new HandshakePacket(
            packet.Id,
            (uint)Math.Clamp(currentTime, 0, uint.MaxValue),
            (uint)Math.Max(0, newDelta)
        );

        connection.SetLastHandshake(handshake);
        await connection.SendAsync(handshake, ct);
    }
}
