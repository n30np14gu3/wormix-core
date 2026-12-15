using System.Collections.Concurrent;
using System.Net;
using System.Text;
using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Session;

namespace wormix_core.Server;

public class AchievementsServer : IServer
{
    public const string SessionIdHeader = "X-PRAGMATIX-CORP-SID";
    public const string Path = "/wormix_achievements/";
    public const string DevPath = "/wormix_achieve_dev/";

    private static readonly string[] Paths = [Path, DevPath];

    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly ConcurrentDictionary<string, AchievementsSessionData> _sessions = new();
    private readonly ConcurrentDictionary<Guid, Task> _requests = new();
    private Task? _listenTask;
    private int _stopRequested;

    public AchievementsServer(string address, int port)
    {
        Address = address;
        Port = port;
        EndPoint = new IPEndPoint(IPAddress.Parse(address), port);
    }

    public string Address { get; }
    public int Port { get; }
    public EndPoint EndPoint { get; }
    public uint MaxPacketSize { get; init; } = TcpServer.DefaultMaxPacketSize;
    public bool IsRunning { get; private set; }

    public void Start()
    {
        if (IsRunning)
            return;
        if (_stopRequested != 0)
            throw new InvalidOperationException("Server was stopped");

        string host = Address == "0.0.0.0" ? "+" : Address;
        foreach (string path in Paths)
            _listener.Prefixes.Add($"http://{host}:{Port}{path}");
        _listener.Start();
        IsRunning = true;
        _listenTask = Listen();
    }

    public void Stop()
    {
        if (Interlocked.Exchange(ref _stopRequested, 1) != 0)
            return;

        IsRunning = false;
        _cancellation.Cancel();
        _listener.Stop();

        try
        {
            _listenTask?.GetAwaiter().GetResult();
            Task.WhenAll(_requests.Values).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            ColorPrint.WriteLine($"{this} stop error: {ex.Message}", ConsoleColor.Red);
        }

        _sessions.Clear();
    }

    public void RegisterSession(AchievementsSessionData sessionData)
    {
        _sessions[sessionData.SessionId] = sessionData;
    }

    public void UnregisterSession(string sessionId)
    {
        _sessions.TryRemove(sessionId, out AchievementsSessionData? _);
    }

    private async Task Listen()
    {
        while (IsRunning)
        {
            try
            {
                HttpListenerContext context = await _listener.GetContextAsync();
                Guid requestId = Guid.NewGuid();
                Task requestTask = Task.Run(() => ProcessContext(context));
                _requests[requestId] = requestTask;
                _ = requestTask.ContinueWith(
                    task => _requests.TryRemove(requestId, out Task? _),
                    TaskContinuationOptions.ExecuteSynchronously
                );
            }
            catch (OperationCanceledException) when (_cancellation.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex) when (ex is HttpListenerException or ObjectDisposedException)
            {
                if (IsRunning)
                {
                    ColorPrint.WriteLine($"{this} accept error: {ex.Message}", ConsoleColor.Red);
                    await Task.Delay(100);
                }
            }
            catch (Exception ex)
            {
                if (IsRunning)
                {
                    ColorPrint.WriteLine($"{this} accept error: {ex.Message}", ConsoleColor.Red);
                    await Task.Delay(100);
                }
            }
        }
    }

    private void ProcessContext(HttpListenerContext context)
    {
        try
        {
            if (!Paths.Contains(context.Request.Url?.AbsolutePath))
            {
                WriteTextResponse(context.Response, 404, "404 Not Found", false);
                return;
            }

            if (context.Request.HttpMethod != "POST")
            {
                WriteTextResponse(context.Response, 405, "405 Method Not Allowed", false);
                return;
            }

            byte[] packet = ReadRequest(context.Request);
            BinaryCommandHeader header = ReadHeader(packet);
            if (header.GetLength() > MaxPacketSize)
                throw new InvalidDataException("Packet is too large");
            if (packet.Length != BinaryCommandHeader.HeaderSize + (int)header.GetLength())
                throw new InvalidDataException("Binary packet length mismatch");

            AchievementsSessionData? sessionData = null;
            if (header.GetCommandId() != AchievementsSession.LoginCommandId)
            {
                string? sessionId = context.Request.Headers[SessionIdHeader];
                if (string.IsNullOrWhiteSpace(sessionId) || !_sessions.TryGetValue(sessionId, out sessionData))
                {
                    WriteTextResponse(context.Response, 401, "401 Unauthorized", true);
                    return;
                }
            }

            AchievementsSession session = new(this, sessionData);
            session.ProcessMessage(packet, header);
            WriteBinaryResponse(context.Response, session.GetResponse(), session.CloseConnection);
        }
        catch (Exception ex) when (ex is InvalidDataException or ArgumentException or EndOfStreamException)
        {
            WriteTextResponse(context.Response, 400, "400 Bad Request", true);
        }
        catch (Exception ex)
        {
            ColorPrint.WriteLine($"{this} request error: {ex.Message}", ConsoleColor.Red);
            WriteTextResponse(context.Response, 500, "500 Internal Server Error", true);
        }
    }

    private byte[] ReadRequest(HttpListenerRequest request)
    {
        long maximumLength = MaxPacketSize + BinaryCommandHeader.HeaderSize;
        if (request.ContentLength64 > maximumLength)
            throw new InvalidDataException("HTTP body is too large");

        if (request.ContentLength64 >= 0)
        {
            byte[] body = new byte[(int)request.ContentLength64];
            ReadExactly(request.InputStream, body, 0, body.Length);
            return body;
        }

        using MemoryStream bodyStream = new();
        byte[] buffer = new byte[8192];
        while (true)
        {
            int read = request.InputStream.Read(buffer, 0, buffer.Length);
            if (read == 0)
                break;
            if (bodyStream.Length + read > maximumLength)
                throw new InvalidDataException("HTTP body is too large");

            bodyStream.Write(buffer, 0, read);
        }

        return bodyStream.ToArray();
    }

    private static BinaryCommandHeader ReadHeader(byte[] packet)
    {
        if (packet.Length < BinaryCommandHeader.HeaderSize)
            throw new InvalidDataException("Incomplete binary header");

        using MemoryStream headerStream = new(packet, 0, BinaryCommandHeader.HeaderSize, false);
        BinaryCommandHeader header = new();
        header.Read(headerStream);
        return header;
    }

    private static void ReadExactly(Stream stream, byte[] buffer, int offset, int count)
    {
        int end = offset + count;
        while (offset < end)
        {
            int read = stream.Read(buffer, offset, end - offset);
            if (read == 0)
                throw new EndOfStreamException("Incomplete HTTP body");

            offset += read;
        }
    }

    private static void WriteBinaryResponse(HttpListenerResponse response, byte[] payload, bool closeConnection)
    {
        response.StatusCode = 200;
        response.ContentType = "application/octet-stream";
        WriteResponse(response, payload, closeConnection);
    }

    private static void WriteTextResponse(HttpListenerResponse response, int statusCode, string message, bool closeConnection)
    {
        response.StatusCode = statusCode;
        response.ContentType = "text/plain; charset=utf-8";
        WriteResponse(response, Encoding.UTF8.GetBytes(message), closeConnection);
    }

    private static void WriteResponse(HttpListenerResponse response, byte[] payload, bool closeConnection)
    {
        response.KeepAlive = !closeConnection;
        response.ContentLength64 = payload.Length;
        if (payload.Length > 0)
            response.OutputStream.Write(payload, 0, payload.Length);

        response.OutputStream.Close();
        if (closeConnection)
            response.Close();
    }
}
