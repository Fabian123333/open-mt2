using System.Net;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer;

public sealed class GameServerHostedService : BackgroundService
{
    private readonly GameTcpServer _server;
    private readonly GameConfig _config;
    private readonly MySqlPlayerRepository _playerRepository;
    private readonly RedisCache _cache;
    private readonly ILogger<GameServerHostedService> _logger;

    public GameServerHostedService(
        GameTcpServer server,
        GameConfig config,
        MySqlPlayerRepository playerRepository,
        RedisCache cache,
        ILogger<GameServerHostedService> logger
    )
    {
        _server = server;
        _config = config;
        _playerRepository = playerRepository;
        _cache = cache;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[APP] Init game application");

        await _playerRepository.TestConnectionAsync(stoppingToken);
        await _cache.InitAsync();

        await _server.RunAsync(IPAddress.Parse(_config.ServerAddress), _config.ServerPort, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("[APP] Closing game application...");
        await _server.StopAsync();
        await _cache.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}
