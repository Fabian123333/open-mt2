using MySqlConnector;

namespace OpenMt2.GameServer.Infrastructure;

public sealed class MySqlPlayerRepository
{
    private readonly string _connectionString;

    public MySqlPlayerRepository(GameConfig config)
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

    public async Task TestConnectionAsync(CancellationToken ct)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1";
        await cmd.ExecuteScalarAsync(ct);
    }

    public async Task<IReadOnlyList<PlayerRow>> GetByAccountIdAsync(uint accountId, CancellationToken ct)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM player WHERE accountId = @accountId";
        cmd.Parameters.AddWithValue("@accountId", accountId);

        var results = new List<PlayerRow>();

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(ReadRow(reader));
        }

        return results;
    }

    public async Task<PlayerRow?> GetByAccountIdAndSlotAsync(uint accountId, byte slot, CancellationToken ct)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM player WHERE accountId = @accountId and slot = @slot LIMIT 1";
        cmd.Parameters.AddWithValue("@accountId", accountId);
        cmd.Parameters.AddWithValue("@slot", slot);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;

        return ReadRow(reader);
    }

    private static PlayerRow ReadRow(MySqlDataReader reader)
    {
        static uint ReadUInt32Clamped(object value)
        {
            try
            {
                var u = Convert.ToUInt32(value);
                return u;
            }
            catch
            {
                var ul = Convert.ToUInt64(value);
                return ul > uint.MaxValue ? uint.MaxValue : (uint)ul;
            }
        }

        return new PlayerRow(
            Id: Convert.ToUInt32(reader["id"]),
            AccountId: Convert.ToUInt32(reader["accountId"]),
            Empire: Convert.ToByte(reader["empire"]),
            PlayerClass: Convert.ToByte(reader["playerClass"]),
            SkillGroup: Convert.ToByte(reader["skillGroup"]),
            PlayTime: Convert.ToUInt32(reader["playTime"]),
            Level: Convert.ToByte(reader["level"]),
            Experience: Convert.ToUInt32(reader["experience"]),
            Gold: Convert.ToUInt32(reader["gold"]),
            St: Convert.ToByte(reader["st"]),
            Ht: Convert.ToByte(reader["ht"]),
            Dx: Convert.ToByte(reader["dx"]),
            Iq: Convert.ToByte(reader["iq"]),
            PositionX: unchecked((uint)Convert.ToInt32(reader["positionX"])),
            PositionY: unchecked((uint)Convert.ToInt32(reader["positionY"])),
            Health: ReadUInt32Clamped(reader["health"]),
            Mana: ReadUInt32Clamped(reader["mana"]),
            Stamina: ReadUInt32Clamped(reader["stamina"]),
            BodyPart: Convert.ToUInt16(reader["bodyPart"]),
            HairPart: Convert.ToUInt16(reader["hairPart"]),
            Name: Convert.ToString(reader["name"]) ?? string.Empty,
            GivenStatusPoints: Convert.ToUInt32(reader["givenStatusPoints"]),
            AvailableStatusPoints: Convert.ToUInt32(reader["availableStatusPoints"]),
            Slot: Convert.ToByte(reader["slot"])
        );
    }

    public sealed record PlayerRow(
        uint Id,
        uint AccountId,
        byte Empire,
        byte PlayerClass,
        byte SkillGroup,
        uint PlayTime,
        byte Level,
        uint Experience,
        uint Gold,
        byte St,
        byte Ht,
        byte Dx,
        byte Iq,
        uint PositionX,
        uint PositionY,
        uint Health,
        uint Mana,
        uint Stamina,
        ushort BodyPart,
        ushort HairPart,
        string Name,
        uint GivenStatusPoints,
        uint AvailableStatusPoints,
        byte Slot
    );
}
