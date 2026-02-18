using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Infrastructure;
using OpenMt2.GameServer.Services;

namespace OpenMt2.GameServer.Handlers;

public sealed class AuthTokenPacketHandler : IPacketHandler<AuthTokenPacket>
{
    private readonly LoadCharactersService _loadCharacters;
    private readonly AuthenticateService _authenticate;
    private readonly GameConfig _config;
    private readonly ILogger<AuthTokenPacketHandler> _logger;

    public AuthTokenPacketHandler(
        LoadCharactersService loadCharacters,
        AuthenticateService authenticate,
        GameConfig config,
        ILogger<AuthTokenPacketHandler> logger
    )
    {
        _loadCharacters = loadCharacters;
        _authenticate = authenticate;
        _config = config;
        _logger = logger;
    }

    public async Task ExecuteAsync(Connection connection, AuthTokenPacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[AuthTokenPacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
            connection.Close();
            return;
        }

        if (connection.State != ConnectionState.Login)
        {
            _logger.LogInformation("[AuthTokenPacketHandler] Unexpected state {State}", connection.State);
        }

        var username = packet.Username;
        var key = packet.Key;

        var auth = await _authenticate.ExecuteAsync(key, username);
        if (!auth.Success)
        {
            connection.Close();
            return;
        }

        if (connection is not GameConnection gameConnection)
        {
            _logger.LogError("[AuthTokenPacketHandler] Connection is not GameConnection");
            connection.Close();
            return;
        }

        gameConnection.SetAccountId(auth.AccountId);

        var players = await _loadCharacters.ExecuteAsync(auth.AccountId, ct);

        if (players.Count > 0)
        {
            await connection.SendAsync(new EmpirePacket(players[0].Empire), ct);

            var ipRaw = _config.RealServerAddress ?? _config.ServerAddress;
            var ipInt = Ip.ToInt(ipRaw);
            var port = (ushort)_config.ServerPort;

            var listPacket = new CharactersInfoPacket();
            foreach (var p in players)
            {
                var info = new CharactersInfoPacket.CharacterInfo(
                    Id: p.Id,
                    Name: p.Name,
                    PlayerClass: p.PlayerClass,
                    Level: p.Level,
                    PlayTime: p.PlayTime,
                    St: p.St,
                    Ht: p.Ht,
                    Dx: p.Dx,
                    Iq: p.Iq,
                    BodyPart: p.BodyPart,
                    NameChange: 0,
                    HairPart: p.HairPart,
                    PositionX: p.PositionX,
                    PositionY: p.PositionY,
                    Ip: ipInt,
                    Port: port,
                    SkillGroup: p.SkillGroup
                );

                listPacket.AddCharacter(p.Slot, info);
            }

            await connection.SendAsync(listPacket, ct);
        }

        await connection.SetStateAsync(ConnectionState.Select, ct);
    }
}
