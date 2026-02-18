using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class LoadCharactersService
{
    private readonly MySqlPlayerRepository _playerRepository;

    public LoadCharactersService(MySqlPlayerRepository playerRepository)
    {
        _playerRepository = playerRepository;
    }

    public Task<IReadOnlyList<MySqlPlayerRepository.PlayerRow>> ExecuteAsync(uint accountId, CancellationToken ct)
        => _playerRepository.GetByAccountIdAsync(accountId, ct);
}
