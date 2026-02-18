using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenMt2.AuthServer;
using OpenMt2.AuthServer.Handlers;
using OpenMt2.AuthServer.Infrastructure;
using OpenMt2.AuthServer.Services;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Handlers;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Networking.Packets.Routes;
using OpenMt2.Core.Protocol;

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddSingleton(_ => AuthConfig.FromEnvironment());

builder.Services.AddSingleton<MySqlAccountRepository>();
builder.Services.AddSingleton<RedisCache>();

builder.Services.AddSingleton<LoginService>();

builder.Services.AddTransient<HandshakePacketHandler>();
builder.Services.AddTransient<LoginRequestPacketHandler>();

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

    // LOGIN_REQUEST (0x6F) - 66 bytes
    registry.Register(
        PacketHeader.LoginRequest,
        new PacketRoute<LoginRequestPacket, LoginRequestPacketHandler>(
            size: 66,
            packetFactory: () => new LoginRequestPacket()
        )
    );

    return registry;
});

builder.Services.AddSingleton<AuthTcpServer>();
builder.Services.AddHostedService<AuthServerHostedService>();

await builder.Build().RunAsync();
