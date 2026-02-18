using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer;

public sealed class GameConnection : Connection
{
    private uint? _accountId;
    private MySqlPlayerRepository.PlayerRow? _selectedPlayer;
    private IReadOnlyList<MySqlItemRepository.ItemRow>? _selectedItems;

    public uint VirtualId { get; set; }

    public GameConnection(TcpClient client, ILogger<GameConnection> logger)
        : base(client, logger)
    {
    }

    public void SetAccountId(uint accountId) => _accountId = accountId;

    public uint? GetAccountId() => _accountId;


    public void SetSelectedItems(IReadOnlyList<MySqlItemRepository.ItemRow> items) => _selectedItems = items;

    public IReadOnlyList<MySqlItemRepository.ItemRow>? GetSelectedItems() => _selectedItems;

    public void SetSelectedPlayer(MySqlPlayerRepository.PlayerRow player) => _selectedPlayer = player;

    public MySqlPlayerRepository.PlayerRow? GetSelectedPlayer() => _selectedPlayer;

    public override async Task OnHandshakeSuccessAsync(CancellationToken ct)
    {
        Logger.LogInformation("[HANDSHAKE] Finished");
        await SetStateAsync(ConnectionState.Login, ct);
    }
}
