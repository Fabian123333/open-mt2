using MySqlConnector;

namespace OpenMt2.AuthServer.Infrastructure;

public sealed class MySqlAccountRepository
{
    private readonly string _connectionString;

    public MySqlAccountRepository(AuthConfig config)
    {
        var csb = new MySqlConnectionStringBuilder
        {
            Server = config.DbHost,
            Port = (uint)config.DbPort,
            UserID = config.DbUser,
            Password = config.DbPassword,
            Database = config.DbName,
            SslMode = MySqlSslMode.None,
        };

        _connectionString = csb.ConnectionString;
    }

    public async Task<(uint Id, string PasswordHash)?> FindByUsernameAsync(string username, CancellationToken ct)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, password FROM account WHERE username = @username LIMIT 1";
        cmd.Parameters.AddWithValue("@username", username);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;

        var id = Convert.ToUInt32(reader["id"]);
        var password = Convert.ToString(reader["password"]) ?? string.Empty;

        return (id, password);
    }

    public async Task TestConnectionAsync(CancellationToken ct)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1";
        await cmd.ExecuteScalarAsync(ct);
    }
}
