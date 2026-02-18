using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharactersInfoPacket : IPacketOut
{
    public const int SlotCount = 4;

    public byte Header => PacketHeader.CharactersList;
    public int Size => 329;
    public string Name => nameof(CharactersInfoPacket);

    private readonly CharacterInfo[] _characters = new CharacterInfo[SlotCount];
    private readonly uint[] _guildIds = new uint[SlotCount];
    private readonly string[] _guildNames = new string[SlotCount];

    public CharactersInfoPacket()
    {
        for (var i = 0; i < SlotCount; i++)
        {
            _characters[i] = default;
            _guildIds[i] = 0;
            _guildNames[i] = string.Empty;
        }
    }

    public void AddCharacter(int slot, in CharacterInfo info, uint guildId = 0, string? guildName = null)
    {
        if (slot < 0 || slot >= SlotCount) return;
        _characters[slot] = info;
        _guildIds[slot] = guildId;
        _guildNames[slot] = guildName ?? string.Empty;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);

        for (var i = 0; i < SlotCount; i++)
        {
            var c = _characters[i];
            writer.WriteUInt32LE(c.Id);
            writer.WriteString(c.Name ?? string.Empty, 25);
            writer.WriteUInt8(c.PlayerClass);
            writer.WriteUInt8(c.Level);
            writer.WriteUInt32LE(c.PlayTime);
            writer.WriteUInt8(c.St);
            writer.WriteUInt8(c.Ht);
            writer.WriteUInt8(c.Dx);
            writer.WriteUInt8(c.Iq);
            writer.WriteUInt16LE(c.BodyPart);
            writer.WriteUInt8(c.NameChange);
            writer.WriteUInt16LE(c.HairPart);
            writer.WriteUInt32LE(0);
            writer.WriteUInt32LE(c.PositionX);
            writer.WriteUInt32LE(c.PositionY);
            writer.WriteUInt32LE(c.Ip);
            writer.WriteUInt16LE(c.Port);
            writer.WriteUInt8(c.SkillGroup);
        }

        for (var i = 0; i < SlotCount; i++)
        {
            writer.WriteUInt32LE(_guildIds[i]);
        }

        for (var i = 0; i < SlotCount; i++)
        {
            writer.WriteString(_guildNames[i], 13);
        }

        writer.WriteUInt32LE(0);
        writer.WriteUInt32LE(0);

        return writer.GetMemory();
    }

    public readonly record struct CharacterInfo(
        uint Id,
        string? Name,
        byte PlayerClass,
        byte Level,
        uint PlayTime,
        byte St,
        byte Ht,
        byte Dx,
        byte Iq,
        ushort BodyPart,
        byte NameChange,
        ushort HairPart,
        uint PositionX,
        uint PositionY,
        uint Ip,
        ushort Port,
        byte SkillGroup
    );
}
