using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Handlers;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Networking.Packets.Routes;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer;
using OpenMt2.GameServer.Handlers;
using OpenMt2.GameServer.Infrastructure;
using OpenMt2.GameServer.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddSingleton(_ => GameConfig.FromEnvironment());

builder.Services.AddSingleton<MySqlPlayerRepository>();
builder.Services.AddSingleton<MySqlItemRepository>();
builder.Services.AddSingleton<RedisCache>();

builder.Services.AddSingleton<AuthenticateService>();
builder.Services.AddSingleton<LoadCharactersService>();
builder.Services.AddSingleton<SelectEmpireService>();
builder.Services.AddSingleton<SelectCharacterService>();
builder.Services.AddSingleton<LoadItemsService>();
builder.Services.AddSingleton<CharacterPointsService>();
builder.Services.AddSingleton<CharacterMoveService>();
builder.Services.AddSingleton<OpenMt2.GameServer.Domain.VirtualIdGenerator>();

builder.Services.AddTransient<HandshakePacketHandler>();
builder.Services.AddTransient<AuthTokenPacketHandler>();
builder.Services.AddTransient<EmpirePacketHandler>();
builder.Services.AddTransient<SelectCharacterPacketHandler>();
builder.Services.AddTransient<EnterGamePacketHandler>();
builder.Services.AddTransient<CharacterMovePacketHandler>();

builder.Services.AddSingleton<PacketRegistry>(sp =>
{
    var registry = new PacketRegistry();

    // HANDSHAKE (0xFF) - 13 bytes
    registry.Register(
        PacketHeader.Handshake,
        new PacketRoute<HandshakePacket, HandshakePacketHandler>(
            size: 13,
            packetFactory: () => new HandshakePacket(0, 0, 0)
        )
    );

    // TOKEN (0x6D) - 52 bytes
    registry.Register(
        PacketHeader.Token,
        new PacketRoute<AuthTokenPacket, AuthTokenPacketHandler>(
            size: 52,
            packetFactory: () => new AuthTokenPacket()
        )
    );

    // EMPIRE (0x5A) - 3 bytes
    registry.Register(
        PacketHeader.Empire,
        new PacketRoute<EmpirePacket, EmpirePacketHandler>(
            size: 3,
            packetFactory: () => new EmpirePacket()
        )
    );

    // SELECT CHARACTER (0x06) - 2 bytes
    registry.Register(
        PacketHeader.SelectCharacter,
        new PacketRoute<SelectCharacterPacket, SelectCharacterPacketHandler>(
            size: 2,
            packetFactory: () => new SelectCharacterPacket()
        )
    );

    // ENTER GAME (0x0A) - 1 byte
    registry.Register(
        PacketHeader.EnterGame,
        new PacketRoute<EnterGamePacket, EnterGamePacketHandler>(
            size: 1,
            packetFactory: () => new EnterGamePacket()
        )
    );

    // CHARACTER MOVE (0x07) - 17 bytes
    registry.Register(
        PacketHeader.CharacterMove,
        new PacketRoute<CharacterMovePacket, CharacterMovePacketHandler>(
            size: 17,
            packetFactory: () => new CharacterMovePacket()
        )
    );

    return registry;
});

builder.Services.AddSingleton<GameTcpServer>();
builder.Services.AddHostedService<GameServerHostedService>();

await builder.Build().RunAsync();
