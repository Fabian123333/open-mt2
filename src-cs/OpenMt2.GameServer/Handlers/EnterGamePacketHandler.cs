using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Domain;
using OpenMt2.GameServer.Services;

namespace OpenMt2.GameServer.Handlers;

public sealed class EnterGamePacketHandler : IPacketHandler<EnterGamePacket>
{
    private const string WelcomeMessage = "[SYSTEM] Welcome to Open Metin2 - An Open Source Project";

    private readonly ILogger<EnterGamePacketHandler> _logger;
    private readonly CharacterPointsService _characterPointsService;

    public EnterGamePacketHandler(ILogger<EnterGamePacketHandler> logger, CharacterPointsService characterPointsService)
    {
        _logger = logger;
        _characterPointsService = characterPointsService;
    }

    public async Task ExecuteAsync(Connection connection, EnterGamePacket packet, CancellationToken ct)
    {
        _logger.LogDebug("[EnterGamePacketHandler] Enter game received, id: {Id}", connection.Id);

        if (connection is not GameConnection gameConnection)
        {
            connection.Close();
            return;
        }

        var player = gameConnection.GetSelectedPlayer();
        if (player is null)
        {
            _logger.LogInformation("[EnterGamePacketHandler] Missing selected player");
            connection.Close();
            return;
        }

        await connection.SetStateAsync(ConnectionState.Game, ct);
        await connection.SendAsync(new GameTimePacket(MonotonicClock.NowMsUInt32), ct);
        await connection.SendAsync(new ChannelPacket(1), ct);

        // Node Player.onSpawn() starts with init() which sends points again.
        await connection.SendAsync(_characterPointsService.Build(player), ct);

        // Node showEntity(): CHARACTER_SPAWN + CHARACTER_INFO.
        var job = Jobs.GetCommonByClassId(player.PlayerClass);
        var movementSpeed = (byte)job.InitialMovementSpeed;
        var attackSpeed = (byte)job.InitialAttackSpeed;
        var level = player.Level == 0 ? 1u : player.Level;

        await connection.SendAsync(
            new CharacterSpawnPacket(
                vid: gameConnection.VirtualId,
                rotation: 0f,
                positionX: player.PositionX,
                positionY: player.PositionY,
                positionZ: 0,
                entityType: 6,
                playerClass: player.PlayerClass,
                movementSpeed: movementSpeed,
                attackSpeed: attackSpeed,
                state: 0,
                affect0: 0,
                affect1: 0
            ),
            ct
        );

        await connection.SendAsync(
            new CharacterInfoPacket(
                vid: gameConnection.VirtualId,
                playerName: player.Name,
                part0: 0,
                part1: 0,
                part2: 0,
                part3: 0,
                empireId: player.Empire,
                guildId: 0,
                level: level,
                rankPoints: 0,
                pkMode: 0,
                mountId: 0
            ),
            ct
        );

        // Node applyInvisibleAffect() immediately sets REVIVE_INVISIBLE and calls updateView(),
        // which sends CHARACTER_UPDATE with the affect flags.
        const uint reviveInvisibleMask = 1u << 26; // AffectBitsTypeEnum.REVIVE_INVISIBLE (27) => bit 26
        await connection.SendAsync(
            new CharacterUpdatePacket(
                vid: gameConnection.VirtualId,
                part0: player.BodyPart,
                part1: 0,
                part2: 0,
                part3: player.HairPart,
                moveSpeed: movementSpeed,
                attackSpeed: attackSpeed,
                state: 0,
                affect0: reviveInvisibleMask,
                affect1: 0,
                guildId: 0,
                rankPoints: 0,
                pkMode: 0,
                mountVnum: 0
            ),
            ct
        );

        // Node welcome chat.
        await connection.SendAsync(
            new ChatOutPacket(
                messageType: 1,
                vid: gameConnection.VirtualId,
                empireId: player.Empire,
                message: WelcomeMessage
            ),
            ct
        );

        // Node sendInventory() on spawn.
        var items = gameConnection.GetSelectedItems();
        if (items is not null)
        {
            foreach (var item in items)
            {
                await connection.SendAsync(
                    new ItemPacket(
                        window: item.Window,
                        position: item.Position,
                        id: item.ProtoId,
                        count: item.Count
                    ),
                    ct
                );
            }
        }

        // TODO: World/Area/AOI spawn + updateView for other entities.
    }
}
