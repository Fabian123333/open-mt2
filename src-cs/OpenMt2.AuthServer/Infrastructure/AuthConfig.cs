namespace OpenMt2.AuthServer.Infrastructure;

public sealed record AuthConfig(
    string ServerAddress,
    int ServerPort,
    string DbHost,
    int DbPort,
    string DbUser,
    string DbPassword,
    string DbName,
    string CacheHost,
    int CachePort
)
{
    public static AuthConfig FromEnvironment()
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

        var address = Environment.GetEnvironmentVariable("AUTH_SERVER_ADDRESS") ?? "127.0.0.1";
        var portRaw = Environment.GetEnvironmentVariable("AUTH_SERVER_PORT") ?? "11002";
        if (!int.TryParse(portRaw, out var port))
        {
            throw new InvalidOperationException($"Invalid AUTH_SERVER_PORT: {portRaw}");
        }

        return new AuthConfig(
            ServerAddress: address,
            ServerPort: port,
            DbHost: Get("DB_HOST"),
            DbPort: GetInt("DB_PORT"),
            DbUser: Get("DB_USER"),
            DbPassword: Get("DB_ROOT_PASSWORD"),
            DbName: Get("AUTH_DB_DATABASE_NAME"),
            CacheHost: Get("CACHE_HOST"),
            CachePort: GetInt("CACHE_PORT")
        );
    }
}
