using System.Buffers.Binary;
using System.Net.Sockets;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking.Packets;
using OpenMt2.Core.Networking.Packets.Impl;
using OpenMt2.Core.Protocol;

namespace OpenMt2.Core.Networking;

public abstract class Connection
{
    private readonly TcpClient _client;
    private readonly NetworkStream _stream;

    protected readonly ILogger Logger;

    private HandshakePacket? _lastHandshake;

    protected Connection(TcpClient client, ILogger logger)
    {
        Id = Guid.NewGuid();
        _client = client;
        _stream = client.GetStream();
        Logger = logger;
    }

    public Guid Id { get; }

    public ConnectionState State { get; private set; }

    public HandshakePacket? LastHandshake => _lastHandshake;

    public async Task SendAsync(IPacketOut packet, CancellationToken ct)
    {
        var bytes = packet.Pack();
        await _stream.WriteAsync(bytes, ct);
    }

    public async Task SetStateAsync(ConnectionState state, CancellationToken ct)
    {
        State = state;
        Logger.LogDebug("[OUT][STATE] value: {State}", (byte)state);
        await SendAsync(new ConnectionStatePacket(state), ct);

        if (state == ConnectionState.Close)
        {
            Close();
        }
    }

    public async Task StartHandshakeAsync(CancellationToken ct)
    {
        await SetStateAsync(ConnectionState.Handshake, ct);

        Span<byte> rand = stackalloc byte[4];
        RandomNumberGenerator.Fill(rand);
        var id = BinaryPrimitives.ReadUInt32LittleEndian(rand);

        var handshake = new HandshakePacket(id, MonotonicClock.NowMsUInt32, 0);
        _lastHandshake = handshake;
        await SendAsync(handshake, ct);
    }

    public void SetLastHandshake(HandshakePacket packet) => _lastHandshake = packet;

    public abstract Task OnHandshakeSuccessAsync(CancellationToken ct);

    public virtual void Close()
    {
        try
        {
            _stream.Close();
            _client.Close();
        }
        catch
        {
            // ignore
        }
    }

    internal Task<int> ReadAsync(Memory<byte> buffer, CancellationToken ct) => _stream.ReadAsync(buffer, ct).AsTask();
}
