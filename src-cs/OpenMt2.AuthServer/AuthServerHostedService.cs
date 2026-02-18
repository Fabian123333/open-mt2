using System.Net;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace OpenMt2.AuthServer;

using OpenMt2.AuthServer.Infrastructure;

public sealed class AuthServerHostedService : BackgroundService
{
    private readonly AuthTcpServer _server;
    private readonly AuthConfig _config;
    private readonly MySqlAccountRepository _accountRepository;
    private readonly RedisCache _cache;
    private readonly ILogger<AuthServerHostedService> _logger;

    public AuthServerHostedService(
        AuthTcpServer server,
        AuthConfig config,
        MySqlAccountRepository accountRepository,
        RedisCache cache,
        ILogger<AuthServerHostedService> logger
    )
    {
        _server = server;
        _config = config;
        _accountRepository = accountRepository;
        _cache = cache;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("[APP] Init auth application");

        await _accountRepository.TestConnectionAsync(stoppingToken);
        await _cache.InitAsync();

        await _server.RunAsync(IPAddress.Parse(_config.ServerAddress), _config.ServerPort, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("[APP] Closing auth application...");
        await _server.StopAsync();
        await _cache.DisposeAsync();
        await base.StopAsync(cancellationToken);
    }
}
