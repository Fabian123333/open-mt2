using Microsoft.Extensions.Logging;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class SelectCharacterService
{
    private readonly MySqlPlayerRepository _playerRepository;
    private readonly ILogger<SelectCharacterService> _logger;

    public SelectCharacterService(MySqlPlayerRepository playerRepository, ILogger<SelectCharacterService> logger)
    {
        _playerRepository = playerRepository;
        _logger = logger;
    }

    public async Task<MySqlPlayerRepository.PlayerRow?> ExecuteAsync(byte slot, uint accountId, CancellationToken ct)
    {
        var player = await _playerRepository.GetByAccountIdAndSlotAsync(accountId, slot, ct);
        if (player is null)
        {
            _logger.LogInformation("[SelectCharacterService] Player not found, slot {Slot}", slot);
        }

        return player;
    }
}
