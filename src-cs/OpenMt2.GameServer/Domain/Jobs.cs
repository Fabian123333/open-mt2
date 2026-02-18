namespace OpenMt2.GameServer.Domain;

public enum JobClassName
{
    Warrior,
    Assassin,
    Sura,
    Shaman,
}

public static class Jobs
{
    public static JobCommon GetCommonByClassId(byte classId)
    {
        var job = classId switch
        {
            0 or 4 => JobClassName.Warrior,
            1 or 5 => JobClassName.Assassin,
            2 or 6 => JobClassName.Sura,
            3 or 7 => JobClassName.Shaman,
            _ => JobClassName.Warrior,
        };

        return job switch
        {
            JobClassName.Warrior => new JobCommon(
                St: 15,
                Ht: 13,
                Dx: 8,
                Iq: 4,
                InitialHp: 700,
                InitialMp: 500,
                InitialStamina: 1000,
                HpPerLvl: 100,
                HpPerHtPoint: 50,
                MpPerLvl: 50,
                MpPerIqPoint: 20,
                InitialAttackSpeed: 150,
                InitialMovementSpeed: 150,
                DefensePerHtPoint: 2,
                AttackPerStPoint: 2,
                AttackPerDxPoint: 0,
                AttackPerIqPoint: 0
            ),
            JobClassName.Assassin => new JobCommon(
                St: 13,
                Ht: 7,
                Dx: 15,
                Iq: 5,
                InitialHp: 700,
                InitialMp: 500,
                InitialStamina: 1000,
                HpPerLvl: 100,
                HpPerHtPoint: 50,
                MpPerLvl: 50,
                MpPerIqPoint: 20,
                InitialAttackSpeed: 150,
                InitialMovementSpeed: 150,
                DefensePerHtPoint: 2,
                AttackPerStPoint: 4,
                AttackPerDxPoint: 1.5,
                AttackPerIqPoint: 0
            ),
            JobClassName.Sura => new JobCommon(
                St: 9,
                Ht: 7,
                Dx: 9,
                Iq: 15,
                InitialHp: 700,
                InitialMp: 700,
                InitialStamina: 1000,
                HpPerLvl: 100,
                HpPerHtPoint: 50,
                MpPerLvl: 50,
                MpPerIqPoint: 20,
                InitialAttackSpeed: 150,
                InitialMovementSpeed: 150,
                DefensePerHtPoint: 2,
                AttackPerStPoint: 2,
                AttackPerDxPoint: 0,
                AttackPerIqPoint: 1.5
            ),
            JobClassName.Shaman => new JobCommon(
                St: 10,
                Ht: 10,
                Dx: 5,
                Iq: 15,
                InitialHp: 700,
                InitialMp: 700,
                InitialStamina: 1000,
                HpPerLvl: 100,
                HpPerHtPoint: 50,
                MpPerLvl: 50,
                MpPerIqPoint: 20,
                InitialAttackSpeed: 150,
                InitialMovementSpeed: 150,
                DefensePerHtPoint: 2,
                AttackPerStPoint: 4,
                AttackPerDxPoint: 0,
                AttackPerIqPoint: 1.5
            ),
            _ => throw new ArgumentOutOfRangeException(nameof(classId)),
        };
    }

    public sealed record JobCommon(
        int St,
        int Ht,
        int Dx,
        int Iq,
        int InitialHp,
        int InitialMp,
        int InitialStamina,
        int HpPerLvl,
        int HpPerHtPoint,
        int MpPerLvl,
        int MpPerIqPoint,
        int InitialAttackSpeed,
        int InitialMovementSpeed,
        int DefensePerHtPoint,
        double AttackPerStPoint,
        double AttackPerDxPoint,
        double AttackPerIqPoint
    );
}
