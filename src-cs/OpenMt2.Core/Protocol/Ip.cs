namespace OpenMt2.Core.Protocol;

public static class Ip
{
    public static uint ToInt(string ip)
    {
        var parts = ip.Split('.', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 4)
        {
            throw new FormatException($"Invalid IPv4: {ip}");
        }

        var a = byte.Parse(parts[0]);
        var b = byte.Parse(parts[1]);
        var c = byte.Parse(parts[2]);
        var d = byte.Parse(parts[3]);

        // Mirrors src/core/util/Ip.ts
        return (uint)(d << 24) + (uint)(c << 16) + (uint)(b << 8) + a;
    }
}
