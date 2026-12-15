using wormix_core.Controllers.Http.Achievements;
using wormix_core.Controllers.Static.Service;
using wormix_core.Handlers;
using wormix_core.Handlers.Achievements;
using wormix_core.Handlers.Service;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Pragmatix.Wormix.Serialization.Client;
using wormix_core.Server;

namespace wormix_core.Session;

public class AchievementsSession : IGameSession
{
    public const uint LoginCommandId = 3001;

    private readonly AchievementsServer _server;
    private readonly Guid _id = Guid.NewGuid();
    private readonly Dictionary<uint, GameMessageHandler> _handlers;
    private readonly MemoryStream _response = new();
    private AchievementsSessionData? _sessionData;

    public AchievementsSession(AchievementsServer server, AchievementsSessionData? sessionData)
    {
        _server = server;
        _sessionData = sessionData;
        _handlers = GetHandlers();
    }

    public bool CloseConnection { get; private set; }

    public void ProcessMessage(byte[] packet, BinaryCommandHeader header)
    {
        int payloadLength = (int)header.GetLength();
        if (packet.Length != BinaryCommandHeader.HeaderSize + payloadLength)
            throw new InvalidDataException("Binary packet length mismatch");

        if (!_handlers.TryGetValue(header.GetCommandId(), out GameMessageHandler? handler))
            return;

        using MemoryStream payload = new(packet, BinaryCommandHeader.HeaderSize, payloadLength, false);
        handler.Handle(payload.ToArray(), header);
    }

    public void RegisterSession(AchieveLogin request, AchieveLoginSuccess response)
    {
        _sessionData = new AchievementsSessionData(response.SessionId, request.Id);
        _server.RegisterSession(_sessionData);
    }

    public byte[] GetResponse()
    {
        return _response.ToArray();
    }

    public Guid GetSessionId() => _id;

    public string GetToken() => _sessionData?.SessionId ?? string.Empty;

    public string SetToken(string token)
    {
        if (_sessionData == null)
            _sessionData = new AchievementsSessionData(token, string.Empty);
        else
            _sessionData.SessionId = token;

        return token;
    }

    public void SendMessage(byte[] message)
    {
        _response.Write(message, 0, message.Length);
    }

    public void SendMessage(ISerializable message, ICommandSerializer serializer)
    {
        using MemoryStream stream = new();
        serializer.SerializeCommand(message, stream);
        SendMessage(stream.ToArray());
    }

    public void CloseSession()
    {
        CloseConnection = true;
    }

    public void UnregisterSession(Guid sessionId)
    {
        _server.UnregisterSession(sessionId.ToString());
    }

    private Dictionary<uint, GameMessageHandler> GetHandlers()
    {
        return new()
        {
            {
                LoginCommandId,
                new AchieveLoginHandler(
                    new AchieveLoginBinarySerializer(),
                    new AchieveLoginController(),
                    new GetAchievementsController(),
                    this
                )
            },
            {
                3002,
                new GetAchievementsHandler(new GetAchievementsBinarySerializer(), new GetAchievementsController(), this)
            },
            {
                3003,
                new IncreaseAchievementsHandler(new IncreaseAchievementsBinarySerializer(), new IncreaseAchievementsController(), this)
            },
            {
                3005,
                new ChooseBonusItemHandler(new ChooseBonusItemBinarySerializer(), new ChooseBonusItemController(), this)
            },
            {
                16,
                new PingHandler(new PingBinarySerializer(), new PingController(), this)
            }
        };
    }
}
