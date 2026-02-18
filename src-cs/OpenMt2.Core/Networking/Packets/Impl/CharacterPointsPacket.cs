using OpenMt2.Core.Networking.Buffers;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking.Packets.Impl;

public sealed class CharacterPointsPacket : IPacketOut
{
    public const int PointsCount = 255;

    private readonly uint[] _points = new uint[PointsCount];

    public byte Header => PacketHeader.CharacterPoints;
    public int Size => 1021;
    public string Name => nameof(CharacterPointsPacket);

    public void AddPoint(int pos, uint value)
    {
        if (pos < 0 || pos >= PointsCount) return;
        _points[pos] = value;
    }

    public ReadOnlyMemory<byte> Pack()
    {
        var writer = new BufferWriter(Header, Size);
        for (var i = 0; i < PointsCount; i++)
        {
            writer.WriteUInt32LE(_points[i]);
        }
        return writer.GetMemory();
    }
}
