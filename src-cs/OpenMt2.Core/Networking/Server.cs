using System.Buffers;
using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenMt2.Core.Networking.Packets;

namespace OpenMt2.Core.Networking;

public abstract class Server
{
    private TcpListener? _listener;

    private readonly Dictionary<Guid, Connection> _connections = new();

    protected readonly ILogger Logger;
    protected readonly PacketRegistry Registry;
    protected readonly IServiceProvider Services;

    protected Server(ILogger logger, PacketRegistry registry, IServiceProvider services)
    {
        Logger = logger;
        Registry = registry;
        Services = services;
    }

    protected abstract Connection CreateConnection(TcpClient client);

    public async Task RunAsync(IPAddress address, int port, CancellationToken ct)
    {
        _listener = new TcpListener(address, port);
        _listener.Start();
        Logger.LogInformation("Server running on: {Address}:{Port} 🔥", address, port);

        try
        {
            while (!ct.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(ct);
                _ = Task.Run(() => HandleClientAsync(client, ct), ct);
            }
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
    }

    public Task StopAsync()
    {
        try
        {
            _listener?.Stop();
        }
        catch
        {
            // ignore
        }

        foreach (var conn in _connections.Values)
        {
            conn.Close();
        }

        return Task.CompletedTask;
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        var connection = CreateConnection(client);
        _connections[connection.Id] = connection;

        Logger.LogDebug("[IN][CONNECT SOCKET EVENT] New connection: ID: {Id}", connection.Id);

        try
        {
            await connection.StartHandshakeAsync(ct);

            var recvBuf = ArrayPool<byte>.Shared.Rent(4096);
            try
            {
                var buffer = new ReceiveBuffer();

                while (!ct.IsCancellationRequested)
                {
                    var read = await connection.ReadAsync(recvBuf, ct);
                    if (read <= 0) break;

                    buffer.Append(recvBuf.AsSpan(0, read));

                    while (buffer.TryPeekHeader(out var header))
                    {
                        if (!Registry.TryGet(header, out var route))
                        {
                            Logger.LogInformation("[IN][PACKET] Unknown header packet: {Header}", header);
                            buffer.Clear();
                            break;
                        }

                        if (!buffer.TryRead(route.Size, out var packetBytes))
                        {
                            break;
                        }

                        Logger.LogDebug("[IN][DATA SOCKET EVENT] Data received from ID: {Id}", connection.Id);
                        await route.DispatchAsync(connection, packetBytes, Services, ct);
                    }
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(recvBuf);
            }

            Logger.LogDebug("[IN][CLOSE SOCKET EVENT] Closing connection: ID: {Id}", connection.Id);
        }
        catch (OperationCanceledException)
        {
            // ignore
        }
        catch (Exception ex)
        {
            Logger.LogDebug("[IN][ERROR SOCKET EVENT] Closing connection: ID: {Id}", connection.Id);
            Logger.LogDebug("[IN][ERROR SOCKET EVENT] Error {Error}", ex.Message);
        }
        finally
        {
            _connections.Remove(connection.Id);
            connection.Close();
        }
    }

    private sealed class ReceiveBuffer
    {
        private byte[] _buffer = new byte[8 * 1024];
        private int _start;
        private int _end;

        public void Append(ReadOnlySpan<byte> data)
        {
            EnsureCapacity(data.Length);
            data.CopyTo(_buffer.AsSpan(_end));
            _end += data.Length;
        }

        public bool TryPeekHeader(out byte header)
        {
            if (_end - _start < 1)
            {
                header = 0;
                return false;
            }

            header = _buffer[_start];
            return true;
        }

        public bool TryRead(int length, out ReadOnlyMemory<byte> bytes)
        {
            if (_end - _start < length)
            {
                bytes = default;
                return false;
            }

            bytes = _buffer.AsMemory(_start, length);
            _start += length;

            if (_start == _end)
            {
                _start = 0;
                _end = 0;
            }
            else if (_start > 4096 && _start > _buffer.Length / 2)
            {
                Compact();
            }

            return true;
        }

        public void Clear()
        {
            _start = 0;
            _end = 0;
        }

        private void EnsureCapacity(int additional)
        {
            var needed = _end + additional;
            if (needed <= _buffer.Length) return;

            Compact();
            needed = _end + additional;
            if (needed <= _buffer.Length) return;

            var newSize = _buffer.Length;
            while (newSize < needed) newSize *= 2;
            var newBuf = new byte[newSize];
            _buffer.AsSpan(_start, _end - _start).CopyTo(newBuf);
            _end -= _start;
            _start = 0;
            _buffer = newBuf;
        }

        private void Compact()
        {
            if (_start == 0) return;
            var len = _end - _start;
            _buffer.AsSpan(_start, len).CopyTo(_buffer);
            _start = 0;
            _end = len;
        }
    }
}
