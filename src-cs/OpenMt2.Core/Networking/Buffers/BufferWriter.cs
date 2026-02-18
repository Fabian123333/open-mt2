using System.Buffers.Binary;
using System.Text;

namespace OpenMt2.Core.Networking.Buffers;

public sealed class BufferWriter
{
    private readonly byte[] _buffer;
    private int _pos = 1;

    public BufferWriter(byte header, int size)
    {
        if (size < 1) throw new ArgumentOutOfRangeException(nameof(size));
        _buffer = new byte[size];
        _buffer[0] = header;
    }

    public ReadOnlyMemory<byte> GetMemory(int? size = null)
    {
        if (size is null) return _buffer;
        return _buffer.AsMemory(0, size.Value);
    }

    public BufferWriter WriteUInt8(byte value)
    {
        _buffer[_pos++] = value;
        return this;
    }

    public BufferWriter WriteUInt16LE(ushort value)
    {
        BinaryPrimitives.WriteUInt16LittleEndian(_buffer.AsSpan(_pos, 2), value);
        _pos += 2;
        return this;
    }

    public BufferWriter WriteUInt32LE(uint value)
    {
        BinaryPrimitives.WriteUInt32LittleEndian(_buffer.AsSpan(_pos, 4), value);
        _pos += 4;
        return this;
    }

    public BufferWriter WriteUInt64LE(ulong value)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(_buffer.AsSpan(_pos, 8), value);
        _pos += 8;
        return this;
    }

    public BufferWriter WriteFloatLE(float value)
    {
        BinaryPrimitives.WriteSingleLittleEndian(_buffer.AsSpan(_pos, 4), value);
        _pos += 4;
        return this;
    }

    public BufferWriter WriteString(string value, int length)
    {
        // Node implementation: writes max (length-1) bytes, null terminates.
        if (length <= 0) return this;
        var bytes = Encoding.ASCII.GetBytes(value);
        var toCopy = Math.Min(bytes.Length, Math.Max(0, length - 1));

        bytes.AsSpan(0, toCopy).CopyTo(_buffer.AsSpan(_pos, toCopy));

        var fillStart = _pos + toCopy;
        var fillEnd = _pos + length - 1;
        if (fillEnd > fillStart)
        {
            Array.Fill(_buffer, (byte)0, fillStart, fillEnd - fillStart);
        }

        _buffer[fillEnd] = 0;
        _pos += length;
        return this;
    }

    public BufferWriter WriteStringFixed(string value, int length)
    {
        if (length <= 0) return this;
        var bytes = Encoding.ASCII.GetBytes(value);
        var toCopy = Math.Min(bytes.Length, length);

        bytes.AsSpan(0, toCopy).CopyTo(_buffer.AsSpan(_pos, toCopy));

        var fillStart = _pos + toCopy;
        var fillEnd = _pos + length;
        if (fillEnd > fillStart)
        {
            Array.Fill(_buffer, (byte)0, fillStart, fillEnd - fillStart);
        }

        _pos += length;
        return this;
    }
}
