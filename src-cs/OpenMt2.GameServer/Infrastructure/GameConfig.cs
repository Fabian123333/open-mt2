namespace OpenMt2.GameServer.Infrastructure;

public sealed record GameConfig(
    string ServerAddress,
    int ServerPort,
    string? RealServerAddress,
    string DbHost,
    int DbPort,
    string DbUser,
    string DbPassword,
    string DbName,
    string CacheHost,
    int CachePort
)
{
    public static GameConfig FromEnvironment()
    {
        static string Get(string key) => Environment.GetEnvironmentVariable(key)
            ?? throw new InvalidOperationException($"Missing env var: {key}");

        static int GetInt(string key)
        {
            var raw = Get(key);
            return int.TryParse(raw, out var value)
                ? value
                : throw new InvalidOperationException($"Invalid int env var {key}: {raw}");
        }

        var address = Environment.GetEnvironmentVariable("GAME_SERVER_ADDRESS") ?? "127.0.0.1";
        var portRaw = Environment.GetEnvironmentVariable("GAME_SERVER_PORT") ?? "13001";
        if (!int.TryParse(portRaw, out var port))
        {
            throw new InvalidOperationException($"Invalid GAME_SERVER_PORT: {portRaw}");
        }

        var realAddress = Environment.GetEnvironmentVariable("REAL_SERVER_ADDRESS");

        return new GameConfig(
            ServerAddress: address,
            ServerPort: port,
            RealServerAddress: string.IsNullOrWhiteSpace(realAddress) ? null : realAddress,
            DbHost: Get("DB_HOST"),
            DbPort: GetInt("DB_PORT"),
            DbUser: Get("DB_USER"),
            DbPassword: Get("DB_ROOT_PASSWORD"),
            DbName: Get("GAME_DB_DATABASE_NAME"),
            CacheHost: Get("CACHE_HOST"),
            CachePort: GetInt("CACHE_PORT")
        );
    }
}
