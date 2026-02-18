using System.Diagnostics;

namespace OpenMt2.Core.Networking;

public static class MonotonicClock
{
    private static readonly double TickToMs = 1000.0 / Stopwatch.Frequency;

    public static double NowMs => Stopwatch.GetTimestamp() * TickToMs;

    public static uint NowMsUInt32
    {
        get
        {
            var ms = NowMs;
            if (ms <= 0) return 0;
            if (ms >= uint.MaxValue) return uint.MaxValue;
            return (uint)ms;
        }
    }
}
