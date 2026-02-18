using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;

namespace OpenMt2.AuthServer;

public sealed class AuthTcpServer : Server
{
    private readonly ILoggerFactory _loggerFactory;

    public AuthTcpServer(
        ILogger<AuthTcpServer> logger,
        PacketRegistry registry,
        IServiceProvider services,
        ILoggerFactory loggerFactory
    ) : base(logger, registry, services)
    {
        _loggerFactory = loggerFactory;
    }

    protected override Connection CreateConnection(TcpClient client)
    {
        return new AuthConnection(client, _loggerFactory.CreateLogger<AuthConnection>());
    }
}
