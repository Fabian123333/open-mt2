using System.Threading;

namespace OpenMt2.GameServer.Domain;

public sealed class VirtualIdGenerator
{
    private int _current;

    public uint Next()
    {
        var next = Interlocked.Increment(ref _current);
        return unchecked((uint)next);
    }
}
