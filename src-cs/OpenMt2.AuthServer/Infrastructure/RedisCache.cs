using StackExchange.Redis;

namespace OpenMt2.AuthServer.Infrastructure;

public sealed class RedisCache : IAsyncDisposable
{
    private readonly string _configuration;
    private ConnectionMultiplexer? _multiplexer;

    public RedisCache(AuthConfig config)
    {
        _configuration = $"{config.CacheHost}:{config.CachePort}";
    }

    public IDatabase Database => _multiplexer?.GetDatabase()
        ?? throw new InvalidOperationException("Redis is not initialized");

    public async Task InitAsync()
    {
        _multiplexer = await ConnectionMultiplexer.ConnectAsync(_configuration);
    }

    public async ValueTask DisposeAsync()
    {
        if (_multiplexer is null) return;
        await _multiplexer.CloseAsync();
        _multiplexer.Dispose();
    }
}
