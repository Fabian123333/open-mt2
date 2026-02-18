using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Protocol;

namespace OpenMt2.AuthServer;

public sealed class AuthConnection : Connection
{
    public AuthConnection(TcpClient client, ILogger<AuthConnection> logger)
        : base(client, logger)
    {
    }

    public override async Task OnHandshakeSuccessAsync(CancellationToken ct)
    {
        Logger.LogInformation("[HANDSHAKE] Finished");
        await SetStateAsync(ConnectionState.Auth, ct);
    }
}
