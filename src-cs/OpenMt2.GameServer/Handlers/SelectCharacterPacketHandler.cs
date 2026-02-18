using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Services;

namespace OpenMt2.GameServer.Handlers;

public sealed class SelectCharacterPacketHandler : IPacketHandler<SelectCharacterPacket>
{
    private readonly SelectCharacterService _selectCharacter;
    private readonly LoadItemsService _loadItems;
    private readonly CharacterPointsService _characterPoints;
    private readonly OpenMt2.GameServer.Domain.VirtualIdGenerator _virtualIds;
    private readonly ILogger<SelectCharacterPacketHandler> _logger;

    public SelectCharacterPacketHandler(
        SelectCharacterService selectCharacter,
        LoadItemsService loadItems,
        CharacterPointsService characterPoints,
        OpenMt2.GameServer.Domain.VirtualIdGenerator virtualIds,
        ILogger<SelectCharacterPacketHandler> logger)
    {
        _selectCharacter = selectCharacter;
        _loadItems = loadItems;
        _characterPoints = characterPoints;
        _virtualIds = virtualIds;
        _logger = logger;
    }

    public async Task ExecuteAsync(Connection connection, SelectCharacterPacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[SelectCharacterPacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
            connection.Close();
            return;
        }

        if (connection is not GameConnection gameConnection)
        {
            connection.Close();
            return;
        }

        var accountId = gameConnection.GetAccountId();
        if (accountId is null)
        {
            _logger.LogInformation("[SelectCharacterPacketHandler] Missing accountId on connection");
            connection.Close();
            return;
        }

        await connection.SetStateAsync(ConnectionState.Loading, ct);

        var player = await _selectCharacter.ExecuteAsync(packet.Slot, accountId.Value, ct);
        if (player is null)
        {
            connection.Close();
            return;
        }

        gameConnection.SetSelectedPlayer(player);

        gameConnection.VirtualId = _virtualIds.Next();

        await connection.SendAsync(new CharacterDetailsPacket(
            vid: gameConnection.VirtualId,
            playerClass: player.PlayerClass,
            playerName: player.Name,
            positionX: player.PositionX,
            positionY: player.PositionY,
            positionZ: 0,
            empireId: player.Empire,
            skillGroup: player.SkillGroup
        ), ct);

        var items = await _loadItems.ExecuteAsync(player.Id, ct);
        gameConnection.SetSelectedItems(items);

        await connection.SendAsync(_characterPoints.Build(player), ct);
    }
}
