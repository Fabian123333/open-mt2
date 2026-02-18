using Microsoft.Extensions.Logging;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class SelectEmpireService
{
    private readonly RedisCache _cache;
    private readonly ILogger<SelectEmpireService> _logger;

    public SelectEmpireService(RedisCache cache, ILogger<SelectEmpireService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<bool> ExecuteAsync(byte empireId, uint accountId)
    {
        var isValid = empireId > 0 && empireId < 4;
        if (!isValid)
        {
            _logger.LogInformation("[SelectEmpireService] Invalid empire {EmpireId}", empireId);
            return false;
        }

        var key = CacheKeyGenerator.CreateEmpireKey(accountId);
        await _cache.Database.StringSetAsync(key, (int)empireId);
        return true;
    }
}
