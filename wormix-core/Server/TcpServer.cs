using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using wormix_core.Extensions;
using wormix_core.Session;

namespace wormix_core.Server;

public class TcpServer : IServer
{
    public const uint DefaultMaxPacketSize = 16 * 1024 * 1024;

    public readonly Guid Id;

    public readonly int Port;

    public EndPoint EndPoint { get; }

    public readonly string Address;

    protected ConcurrentDictionary<Guid, TcpSession> Sessions = new();

    public bool IsRunning { get; private set; }

    public uint MaxPacketSize { get; init; } = DefaultMaxPacketSize;

    private readonly TcpListener _listener;

    private readonly CancellationTokenSource _serverCancellation = new();

    private Task? _listenTask;

    private int _stopRequested;

    public TcpServer(IPAddress address, int port) : this(new IPEndPoint(address, port)) {}

    public TcpServer(string address, int port) : this(new IPEndPoint(IPAddress.Parse(address), port)) {}

    public TcpServer(DnsEndPoint endpoint) : this(endpoint, endpoint.Host, endpoint.Port) {}

    public TcpServer(IPEndPoint endpoint) : this(endpoint, endpoint.Address.ToString(), endpoint.Port) {}

    private TcpServer(EndPoint endpoint, string address, int port)
    {
        Port = port;
        EndPoint = endpoint;
        Address = address;
        Id = Guid.NewGuid();
        _listener = new TcpListener((IPEndPoint)endpoint);
    }

    public void Start()
    {
        if (IsRunning)
            return;
        if (_stopRequested != 0)
            throw new InvalidOperationException("Server was stopped");

        _listener.Start();
        IsRunning = true;
        _listenTask = BeginListen();
    }

    public void Stop()
    {
        if (Interlocked.Exchange(ref _stopRequested, 1) != 0)
            return;

        IsRunning = false;
        _serverCancellation.Cancel();
        _listener.Stop();

        try
        {
            _listenTask?.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            ColorPrint.WriteLine($"{this} listener stop error: {ex.Message}", ConsoleColor.Red);
        }

        foreach (Guid sessionId in Sessions.Keys)
            UnregisterSession(sessionId);
    }

    public TcpSession? FindSession(Guid id)
    {
        return Sessions.TryGetValue(id, out TcpSession? session) ? session : null;
    }

    public void UnregisterSession(Guid id)
    {
        if (Sessions.TryRemove(id, out TcpSession? session))
            session.StopSession();
    }

    public void BroadcastMessage(byte[] message)
    {
        foreach (var client in Sessions)
            client.Value.SendMessage(message);
    }

    private async Task BeginListen()
    {
        while (IsRunning)
        {
            TcpClient? newClient = null;
            TcpSession? session = null;
            Guid sessionId = Guid.NewGuid();
            try
            {
                newClient = await _listener.AcceptTcpClientAsync(_serverCancellation.Token);
                session = CreateSession();
                session.SetupSession(sessionId, newClient);

                if (!Sessions.TryAdd(sessionId, session))
                    throw new InvalidOperationException($"Duplicate session id {sessionId}");

                newClient = null;
                session.StartSession();
            }
            catch (OperationCanceledException) when (_serverCancellation.IsCancellationRequested)
            {
                newClient?.Close();
                break;
            }
            catch (Exception ex)
            {
                newClient?.Close();
                if (session != null)
                {
                    Sessions.TryRemove(sessionId, out TcpSession? _);
                    session.StopSession();
                }

                if (IsRunning)
                {
                    ColorPrint.WriteLine($"{this} session accept error: {ex.Message}", ConsoleColor.Red);
                    try
                    {
                        await Task.Delay(100, _serverCancellation.Token);
                    }
                    catch (OperationCanceledException)
                    {
                    }
                }
            }
        }
    }

    protected virtual TcpSession CreateSession()
    {
        return new TcpSession(this);
    }
}
