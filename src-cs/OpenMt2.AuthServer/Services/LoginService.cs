using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using OpenMt2.AuthServer.Infrastructure;
using OpenMt2.Core.Protocol;

namespace OpenMt2.AuthServer.Services;

public sealed class LoginService
{
    private const int TokenExpirationSeconds = 60 * 60 * 24;

    private readonly MySqlAccountRepository _accountRepository;
    private readonly RedisCache _cache;
    private readonly ILogger<LoginService> _logger;

    public LoginService(MySqlAccountRepository accountRepository, RedisCache cache, ILogger<LoginService> logger)
    {
        _accountRepository = accountRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<(bool Success, uint Token, string? ErrorStatus)> ExecuteAsync(
        string username,
        string password,
        CancellationToken ct
    )
    {
        var account = await _accountRepository.FindByUsernameAsync(username, ct);

        if (account is null)
        {
            _logger.LogInformation("[LoginService] Username not found for username {Username}", username);
            return (false, 0, LoginStatus.LoginOrPassIncorrect);
        }

        var isPasswordValid = BCrypt.Net.BCrypt.Verify(password, account.Value.PasswordHash);
        if (!isPasswordValid)
        {
            _logger.LogInformation("[LoginService] Invalid password for username {Username}", username);
            return (false, 0, LoginStatus.LoginOrPassIncorrect);
        }

        Span<byte> rand = stackalloc byte[4];
        RandomNumberGenerator.Fill(rand);
        var token = BinaryPrimitives.ReadUInt32LittleEndian(rand);

        var key = CacheKeyGenerator.CreateTokenKey(token.ToString());
        var payload = JsonSerializer.Serialize(new { username, accountId = account.Value.Id });

        await _cache.Database.StringSetAsync(key, payload, expiry: TimeSpan.FromSeconds(TokenExpirationSeconds));

        return (true, token, null);
    }
}
