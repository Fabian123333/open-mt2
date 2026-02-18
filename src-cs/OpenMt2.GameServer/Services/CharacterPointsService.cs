using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;
using OpenMt2.GameServer.Domain;
using OpenMt2.GameServer.Infrastructure;

namespace OpenMt2.GameServer.Services;

public sealed class CharacterPointsService
{
    private const uint MaxLevel = 99;
    private const uint PointsPerLevel = 3;

    private static readonly uint[] ExpTable =
    [
        300, 800, 1500, 2500, 4300, 7200, 11000, 17000, 24000, 33000,
        43000, 58000, 76000, 100000, 130000, 169000, 219000, 283000, 365000, 472000,
        610000, 705000, 813000, 937000, 1077000, 1237000, 1418000, 1624000, 1857000, 2122000,
        2421000, 2761000, 3145000, 3580000, 4073000, 4632000, 5194000, 5717000, 6264000, 6837000,
        7600000, 8274000, 8990000, 9753000, 10560000, 11410000, 12320000, 13270000, 14280000, 15340000,
        16870000, 18960000, 19980000, 21420000, 22930000, 24530000, 26200000, 27960000, 29800000, 32780000,
        36060000, 39670000, 43640000, 48000000, 52800000, 58080000, 63890000, 70280000, 77310000, 85040000,
        93540000, 102900000, 113200000, 124500000, 137000000, 150700000, 165700000, 236990000, 260650000, 286780000,
        315380000, 346970000, 381680000, 419770000, 461760000, 508040000, 558740000, 614640000, 676130000, 743730000,
        1041222000, 1145344200, 1259878620, 1385866482, 1524453130, 1676898443, 1844588288, 2029047116, 2050000000,
    ];

    public CharacterPointsPacket Build(in MySqlPlayerRepository.PlayerRow player)
    {
        var packet = new CharacterPointsPacket();

        var job = Jobs.GetCommonByClassId(player.PlayerClass);

        var level = player.Level == 0 ? 1u : player.Level;
        if (level > MaxLevel) level = MaxLevel;

        var st = player.St == 0 ? (uint)job.St : player.St;
        var ht = player.Ht == 0 ? (uint)job.Ht : player.Ht;
        var dx = player.Dx == 0 ? (uint)job.Dx : player.Dx;
        var iq = player.Iq == 0 ? (uint)job.Iq : player.Iq;

        var exp = player.Experience;
        var neededExp = GetNeededExperience(level);

        var (givenStatus, availableStatus) = CalcStatusPoints(
            level: level,
            experience: exp,
            neededExperience: neededExp,
            givenStatusPoints: player.GivenStatusPoints,
            availableStatusPoints: player.AvailableStatusPoints
        );

        var maxHealth = (uint)(job.InitialHp + ht * (uint)job.HpPerHtPoint + level * (uint)job.HpPerLvl);
        var maxMana = (uint)(job.InitialMp + iq * (uint)job.MpPerIqPoint + level * (uint)job.MpPerLvl);

        var stamina = player.Stamina == 0 ? (uint)job.InitialStamina : player.Stamina;

        var attackSpeed = (uint)job.InitialAttackSpeed;
        var moveSpeed = (uint)job.InitialMovementSpeed;

        var attackGrade = (uint)Math.Floor(
            level * 2 +
            job.AttackPerStPoint * st +
            job.AttackPerIqPoint * iq +
            job.AttackPerDxPoint * dx
        );

        var magicAttGrade = (uint)Math.Floor(level * 2d + 2d * iq);

        var defense = (uint)Math.Floor(level + job.DefensePerHtPoint * (double)ht);
        var defenseGrade = defense;

        var magicDefGrade = (uint)Math.Floor(level + (iq * 3 + ht / 3.0 + defense / 2.0));

        // Mirror Node behavior: only some points are non-zero initially;
        // packet still includes all 255 values (default 0).
        packet.AddPoint(Points.Level, level);
        packet.AddPoint(Points.Experience, exp);
        packet.AddPoint(Points.NeededExperience, neededExp);
        packet.AddPoint(Points.Health, maxHealth);
        packet.AddPoint(Points.MaxHealth, maxHealth);
        packet.AddPoint(Points.Mana, maxMana);
        packet.AddPoint(Points.MaxMana, maxMana);
        packet.AddPoint(Points.Stamina, stamina);
        packet.AddPoint(Points.Gold, player.Gold);
        packet.AddPoint(Points.St, st);
        packet.AddPoint(Points.Ht, ht);
        packet.AddPoint(Points.Dx, dx);
        packet.AddPoint(Points.Iq, iq);
        packet.AddPoint(Points.DefenseGrade, defenseGrade);
        packet.AddPoint(Points.AttackSpeed, attackSpeed);
        packet.AddPoint(Points.AttackGrade, attackGrade);
        packet.AddPoint(Points.MoveSpeed, moveSpeed);
        packet.AddPoint(Points.Defense, defense);
        packet.AddPoint(Points.MagicAttGrade, magicAttGrade);
        packet.AddPoint(Points.MagicDefGrade, magicDefGrade);
        packet.AddPoint(Points.PlayTime, player.PlayTime);
        packet.AddPoint(Points.StatusPoints, availableStatus);

        return packet;
    }

    private static uint GetNeededExperience(uint level)
    {
        if (level < 1 || level > ExpTable.Length) return 0;
        return ExpTable[level - 1];
    }

    private static (uint GivenStatusPoints, uint AvailableStatusPoints) CalcStatusPoints(
        uint level,
        uint experience,
        uint neededExperience,
        uint givenStatusPoints,
        uint availableStatusPoints)
    {
        // Port of Node PlayerPoints.calcStatusPoints
        var baseStatusPoints = (level - 1) * PointsPerLevel;

        var experienceRatio = neededExperience == 0 ? 0 : (double)experience / neededExperience;
        var totalStatusPoints = (uint)Math.Floor(baseStatusPoints + experienceRatio * 4);

        long given = givenStatusPoints;
        long available = availableStatusPoints;

        var excessPoints = given - totalStatusPoints;
        available -= Math.Min(excessPoints, available);

        given -= excessPoints;
        available += totalStatusPoints - given;
        given = totalStatusPoints;

        if (available < 0) available = 0;
        if (given < 0) given = 0;

        return ((uint)given, (uint)available);
    }
}
