using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class AuthenticateService
{
    private readonly RedisCache _cache;
    private readonly ILogger<AuthenticateService> _logger;

    public AuthenticateService(RedisCache cache, ILogger<AuthenticateService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task<(bool Success, uint AccountId)> ExecuteAsync(uint key, string username)
    {
        var cacheKey = CacheKeyGenerator.CreateTokenKey(key.ToString());
        var exists = await _cache.Database.KeyExistsAsync(cacheKey);
        if (!exists)
        {
            _logger.LogInformation("[AuthenticateService] Invalid token for username: {Username}", username);
            return (false, 0);
        }

        var raw = await _cache.Database.StringGetAsync(cacheKey);
        if (raw.IsNullOrEmpty)
        {
            _logger.LogInformation("[AuthenticateService] Invalid token for username: {Username}", username);
            return (false, 0);
        }

        TokenPayload? payload;
        try
        {
            payload = JsonSerializer.Deserialize<TokenPayload>(raw.ToString());
        }
        catch
        {
            payload = null;
        }

        if (payload is null || !string.Equals(payload.Username, username, StringComparison.Ordinal))
        {
            _logger.LogInformation("[AuthenticateService] Invalid token for username: {Username}", username);
            return (false, 0);
        }

        return (true, payload.AccountId);
    }

    private sealed record TokenPayload(
        [property: JsonPropertyName("username")] string Username,
        [property: JsonPropertyName("accountId")] uint AccountId
    );
}
