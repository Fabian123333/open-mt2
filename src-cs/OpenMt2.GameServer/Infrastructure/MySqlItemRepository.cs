using MySqlConnector;

namespace OpenMt2.GameServer.Infrastructure;

public sealed class MySqlItemRepository
{
    private readonly string _connectionString;

    public MySqlItemRepository(GameConfig config)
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

    public async Task<IReadOnlyList<ItemRow>> GetByOwnerIdAsync(uint ownerId, CancellationToken ct)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM item WHERE ownerId = @ownerId";
        cmd.Parameters.AddWithValue("@ownerId", ownerId);

        var result = new List<ItemRow>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            result.Add(ReadRow(reader));
        }

        return result;
    }

    private static ItemRow ReadRow(MySqlDataReader reader)
    {
        return new ItemRow(
            Id: Convert.ToUInt32(reader["id"]),
            OwnerId: Convert.ToUInt32(reader["ownerId"]),
            Window: Convert.ToByte(reader["window"]),
            Position: Convert.ToUInt16(reader["position"]),
            Count: Convert.ToByte(reader["count"]),
            ProtoId: Convert.ToUInt32(reader["protoId"])
        );
    }

    public sealed record ItemRow(
        uint Id,
        uint OwnerId,
        byte Window,
        ushort Position,
        byte Count,
        uint ProtoId
    );
}
