using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Services;

namespace OpenMt2.GameServer.Handlers;

public sealed class CharacterMovePacketHandler : IPacketHandler<CharacterMovePacket>
{
    private readonly ILogger<CharacterMovePacketHandler> _logger;
    private readonly CharacterMoveService _characterMoveService;

    public CharacterMovePacketHandler(ILogger<CharacterMovePacketHandler> logger, CharacterMoveService characterMoveService)
    {
        _logger = logger;
        _characterMoveService = characterMoveService;
    }

    public async Task ExecuteAsync(Connection connection, CharacterMovePacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[CharacterMovePacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
            connection.Close();
            return;
        }

        if (connection is not GameConnection gameConnection)
        {
            connection.Close();
            return;
        }

        if (connection.State != ConnectionState.Game)
        {
            _logger.LogInformation("[CharacterMovePacketHandler] Received move while not in GAME state");
            connection.Close();
            return;
        }

        await _characterMoveService.ExecuteAsync(gameConnection, packet, ct);
    }
}
