using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;

namespace OpenMt2.GameServer;

public sealed class GameTcpServer : Server
{
    private readonly ILoggerFactory _loggerFactory;

    public GameTcpServer(
        ILogger<GameTcpServer> logger,
        PacketRegistry registry,
        IServiceProvider services,
        ILoggerFactory loggerFactory
    ) : base(logger, registry, services)
    {
        _loggerFactory = loggerFactory;
    }

    protected override Connection CreateConnection(TcpClient client)
    {
        return new GameConnection(client, _loggerFactory.CreateLogger<GameConnection>());
    }
}
