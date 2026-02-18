using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.GameServer.Services;

namespace OpenMt2.GameServer.Handlers;

public sealed class EmpirePacketHandler : IPacketHandler<EmpirePacket>
{
    private readonly SelectEmpireService _selectEmpire;
    private readonly ILogger<EmpirePacketHandler> _logger;

    public EmpirePacketHandler(SelectEmpireService selectEmpire, ILogger<EmpirePacketHandler> logger)
    {
        _selectEmpire = selectEmpire;
        _logger = logger;
    }

    public async Task ExecuteAsync(Connection connection, EmpirePacket packet, CancellationToken ct)
    {
        if (!packet.IsValid)
        {
            _logger.LogError("[EmpirePacketHandler] Packet invalid: {Error}", packet.ErrorMessage);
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
            _logger.LogInformation("[EmpirePacketHandler] Missing accountId on connection");
            connection.Close();
            return;
        }

        var ok = await _selectEmpire.ExecuteAsync(packet.EmpireId, accountId.Value);
        if (!ok)
        {
            connection.Close();
            return;
        }
    }
}
