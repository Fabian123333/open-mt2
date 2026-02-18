using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;

namespace OpenMt2.GameServer.Services;

public sealed class CharacterMoveService
{
    private readonly ILogger<CharacterMoveService> _logger;
    private readonly CharacterPointsService _characterPointsService;

    public CharacterMoveService(ILogger<CharacterMoveService> logger, CharacterPointsService characterPointsService)
    {
        _logger = logger;
        _characterPointsService = characterPointsService;
    }

    public async Task ExecuteAsync(GameConnection connection, CharacterMovePacket packet, CancellationToken ct)
    {
        var player = connection.GetSelectedPlayer();
        if (player is null)
        {
            _logger.LogInformation("[CharacterMoveService] Missing selected player");
            connection.Close();
            return;
        }

        // Node logic: on MOVE it adds 500 EXP and sends full points packet.
        if (packet.MovementType == 1) // MovementTypeEnum.MOVE
        {
            var updated = player with { Experience = player.Experience + 500 };
            connection.SetSelectedPlayer(updated);
            await connection.SendAsync(_characterPointsService.Build(updated), ct);
            player = updated;
        }

        // Keep the in-memory position updated for later persistence/parity.
        var moved = player with { PositionX = packet.PositionX, PositionY = packet.PositionY };
        connection.SetSelectedPlayer(moved);

        // Node broadcasts CharacterMoveOutPacket to nearby players only.
        // AOI/world is not implemented yet in C#.
    }
}
