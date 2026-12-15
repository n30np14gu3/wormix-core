using System.Net.Sockets;
using StackExchange.Redis;
using wormix_core.Extensions;
using wormix_core.Handlers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Server;

namespace wormix_core.Session;

public class TcpSession : IGameSession
{
    public readonly TcpServer Server;

    protected TcpClient? sessionClient { get; private set; }

    protected Dictionary<uint, GameMessageHandler> handlers { get; private set; }

    protected Guid Id;

    private readonly Thread _sessionThread;

    private readonly ConnectionMultiplexer _redisConnection;

    public readonly IDatabase Cache;

    private readonly CancellationTokenSource _sessionCancellation = new();

    private readonly object _sendLock = new();

    private int _stopped;

    private string _token;

    public TcpSession(TcpServer server)
    {
        _redisConnection = ConnectionMultiplexer.Connect($"{Config.RedisConfig?.Host}:{Config.RedisConfig?.Port}");
        _redisConnection.ConnectionFailed += RedisConnectionOnConnectionFailed;
        Cache = _redisConnection.GetDatabase();

        handlers = new();
        _token = string.Empty;
        Server = server;
        _sessionThread = new Thread(MessageLoop);
    }

    private void RedisConnectionOnConnectionFailed(object? sender, ConnectionFailedEventArgs e)
    {
        ColorPrint.WriteLine($"{this}\t[{Id}] Redis connection was closed!", ConsoleColor.Red);
        CloseSession();
    }

    public void SetupSession(Guid id, TcpClient client)
    {
        Id = id;
        sessionClient = client;
    }

    public void StartSession()
    {
        _sessionThread.Start();
    }

    public void CloseSession()
    {
        _sessionCancellation.Cancel();
        try
        {
            sessionClient?.Client.Close();
        }
        catch (ObjectDisposedException)
        {
        }
        catch (SocketException)
        {
        }
    }

    public void StopSession()
    {
        if (Interlocked.Exchange(ref _stopped, 1) != 0)
            return;

        CloseSession();
        try
        {
            Facades.Cache.ClearCache(this);
        }
        catch (Exception ex)
        {
            ColorPrint.WriteLine($"[{this}] Cache cleanup error: {ex.Message}", ConsoleColor.Red);
        }
        finally
        {
            OnDisconnected();
        }
    }

    public string GetToken() => _token;

    public string SetToken(string token) => _token = token;

    public void SendMessage(byte[] message)
    {
        TcpClient? client = sessionClient;
        if (message.Length == 0 || client == null)
            return;

        lock (_sendLock)
        {
            int sentTotal = 0;
            while (sentTotal < message.Length)
            {
                int sent = client.Client.Send(
                    message,
                    sentTotal,
                    message.Length - sentTotal,
                    SocketFlags.None
                );
                if (sent == 0)
                    throw new EndOfStreamException("Connection closed while sending packet");

                sentTotal += sent;
            }
        }
    }

    public void SendMessage(ISerializable message, ICommandSerializer serializer)
    {
        using MemoryStream stream = new();
        serializer.SerializeCommand(message, stream);
        SendMessage(stream.ToArray());
    }

    public NetworkStream GetStream() => sessionClient?.GetStream()!;

    public void SendTo(Guid sessionId, byte[] message)
    {
        var session = Server.FindSession(sessionId);
        if (session == null)
            return;

        session.SendMessage(message);
    }

    public void UnregisterSession(Guid sessionId)
    {
        Server.UnregisterSession(sessionId);
    }

    protected virtual void OnConnected()
    {
        if (handlers.Count == 0)
            handlers = GetHandlers();
    }

    protected virtual void OnDisconnected()
    {
        _redisConnection.ConnectionFailed -= RedisConnectionOnConnectionFailed;
        _redisConnection.Close();
    }

    protected virtual void OnMessage(Stream dataStream)
    {
        ProcessMessage(dataStream);
    }

    private void MessageLoop()
    {
        try
        {
            OnConnected();
            while (sessionClient != null && !_sessionCancellation.IsCancellationRequested)
                OnMessage(sessionClient.GetStream());
        }
        catch (EndOfStreamException ex)
        {
            ColorPrint.WriteLine($"[{this}] Connection closed: {ex.Message}", ConsoleColor.Gray);
        }
        catch (InvalidDataException ex)
        {
            ColorPrint.WriteLine($"[{this}] Invalid packet: {ex.Message}", ConsoleColor.Red);
        }
        catch (ArgumentException ex)
        {
            ColorPrint.WriteLine($"[{this}] Argument exception: {ex.Message}", ConsoleColor.Red);
        }
        catch (Exception ex)
        {
            if (!_sessionCancellation.IsCancellationRequested)
            {
                ColorPrint.WriteLine($"[{this}] Unknown error: {ex.Message}", ConsoleColor.Red);
                ColorPrint.WriteLine($"[{this}] Closing client connection", ConsoleColor.Red);
            }
        }
        finally
        {
            Server.UnregisterSession(Id);
        }
    }

    public Guid GetSessionId() => Id;

    protected virtual Dictionary<uint, GameMessageHandler> GetHandlers()
    {
        return new();
    }

    protected void ProcessMessage(Stream dataStream, bool log = true)
    {
        byte[] headerData = new byte[BinaryCommandHeader.HeaderSize];
        if (dataStream.Read(headerData, 0, 1) == 0)
            throw new EndOfStreamException("Client disconnected");

        ReadExactly(dataStream, headerData, 1, headerData.Length - 1);

        BinaryCommandHeader cmd = new BinaryCommandHeader();
        using (MemoryStream headerStream = new(headerData))
            cmd.Read(headerStream);

        if (log)
        {
            ColorPrint.WriteLine($"[{this}] New data: {sessionClient?.Available}", ConsoleColor.Green);
            ColorPrint.WriteLine($"[{this}] CMD ID: {cmd.GetCommandId()}", ConsoleColor.Green);
            ColorPrint.WriteLine($"[{this}] Length: {cmd.GetLength()}", ConsoleColor.Green);
        }

        if (cmd.GetLength() > Server.MaxPacketSize)
            throw new InvalidDataException($"Packet length {cmd.GetLength()} exceeds limit {Server.MaxPacketSize}");

        byte[] data = new byte[(int)cmd.GetLength()];
        if (data.Length != 0)
        {
            ReadExactly(dataStream, data, 0, data.Length);
            if (log)
                ColorPrint.WriteLine($"[{this}] RAW:\n{HexDump.HexDump.Format(data)}", ConsoleColor.Yellow);
        }

        if (handlers.TryGetValue(cmd.GetCommandId(), out GameMessageHandler? handler))
        {
            if (log)
                ColorPrint.WriteLine($"[{this}] Processing via: {handler}", ConsoleColor.DarkGreen);
            handler.Handle(data, cmd);
        }
        else if (log)
        {
            ColorPrint.WriteLine($"[{this}] Unknown CMD ID", ConsoleColor.Red);
        }
    }

    private static void ReadExactly(Stream stream, byte[] buffer, int offset, int count)
    {
        int end = offset + count;
        while (offset < end)
        {
            int read = stream.Read(buffer, offset, end - offset);
            if (read == 0)
                throw new EndOfStreamException($"Incomplete packet: received {offset} of {end} bytes");

            offset += read;
        }
    }
}
