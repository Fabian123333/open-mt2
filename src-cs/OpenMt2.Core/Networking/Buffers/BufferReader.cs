using System.Buffers.Binary;
using System.Text;

namespace OpenMt2.Core.Networking.Buffers;

public sealed class BufferReader
{
    private int _pos;
    private ReadOnlyMemory<byte> _buffer;

    public void SetBuffer(ReadOnlyMemory<byte> buffer, bool skipHeader = true)
    {
        _buffer = buffer;
        _pos = skipHeader ? 1 : 0;
    }

    public uint ReadUInt32LE()
    {
        var value = BinaryPrimitives.ReadUInt32LittleEndian(_buffer.Span.Slice(_pos, 4));
        _pos += 4;
        return value;
    }

    public ushort ReadUInt16LE()
    {
        var value = BinaryPrimitives.ReadUInt16LittleEndian(_buffer.Span.Slice(_pos, 2));
        _pos += 2;
        return value;
    }

    public byte ReadUInt8()
    {
        var value = _buffer.Span[_pos];
        _pos += 1;
        return value;
    }

    public string ReadString(int size = 0)
    {
        var remaining = _buffer.Length - _pos;
        if (size <= 0 || size > remaining) size = remaining;

        var span = _buffer.Span.Slice(_pos, size);
        var nullIndex = span.IndexOf((byte)0);

        string result;
        if (nullIndex == -1)
        {
            result = Encoding.ASCII.GetString(span);
        }
        else
        {
            result = Encoding.ASCII.GetString(span.Slice(0, nullIndex));
        }

        _pos += size;
        return result;
    }
}
