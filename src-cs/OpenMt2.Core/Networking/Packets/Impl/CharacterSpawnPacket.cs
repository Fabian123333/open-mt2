using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterSpawnPacket : IPacketOut
{
    public byte Header => PacketHeader.CharacterSpawn;
    public int Size => 35;
    public string Name => nameof(CharacterSpawnPacket);

    private readonly uint _vid;
    private readonly float _rotation;
    private readonly uint _positionX;
    private readonly uint _positionY;
    private readonly uint _positionZ;
    private readonly byte _entityType;
    private readonly ushort _playerClass;
    private readonly byte _movementSpeed;
    private readonly byte _attackSpeed;
    private readonly byte _state;
    private readonly uint _affect0;
    private readonly uint _affect1;

    public CharacterSpawnPacket(
        uint vid,
        float rotation,
        uint positionX,
        uint positionY,
        uint positionZ,
        byte entityType,
        ushort playerClass,
        byte movementSpeed,
        byte attackSpeed,
        byte state,
        uint affect0,
        uint affect1)
    {
        _vid = vid;
        _rotation = rotation;
        _positionX = positionX;
        _positionY = positionY;
        _positionZ = positionZ;
        _entityType = entityType;
        _playerClass = playerClass;
        _movementSpeed = movementSpeed;
        _attackSpeed = attackSpeed;
        _state = state;
        _affect0 = affect0;
        _affect1 = affect1;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        writer.WriteUInt32LE(_vid);
        writer.WriteFloatLE(_rotation);
        writer.WriteUInt32LE(_positionX);
        writer.WriteUInt32LE(_positionY);
        writer.WriteUInt32LE(_positionZ);
        writer.WriteUInt8(_entityType);
        writer.WriteUInt16LE(_playerClass);
        writer.WriteUInt8(_movementSpeed);
        writer.WriteUInt8(_attackSpeed);
        writer.WriteUInt8(_state);
        writer.WriteUInt32LE(_affect0);
        writer.WriteUInt32LE(_affect1);
        return writer.GetMemory();
    }
}
