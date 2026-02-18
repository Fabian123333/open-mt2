using Microsoft.Extensions.Logging;
using OpenMt2.AuthServer.Services;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;

namespace OpenMt2.AuthServer.Handlers;

public sealed class LoginRequestPacketHandler : IPacketHandler<LoginRequestPacket>
{
    private const byte LoginSuccessResult = 1;

    private readonly LoginService _loginService;
    private readonly ILogger<LoginRequestPacketHandler> _logger;

    public LoginRequestPacketHandler(LoginService loginService, ILogger<LoginRequestPacketHandler> logger)
    {
        _loginService = loginService;
        _logger = logger;
    }

    public async Task ExecuteAsync(Connection connection, LoginRequestPacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[LoginRequestPacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
            connection.Close();
            return;
        }

        var (success, token, errorStatus) = await _loginService.ExecuteAsync(packet.Username, packet.Password, ct);

        if (!success)
        {
            connection.SendAsync(new LoginFailedPacket(errorStatus ?? string.Empty), ct).Forget();
            return;
        }

        connection.SendAsync(new LoginSuccessPacket(token, LoginSuccessResult), ct).Forget();
    }
}

internal static class TaskExtensions
{
    public static void Forget(this Task task) { }
}
