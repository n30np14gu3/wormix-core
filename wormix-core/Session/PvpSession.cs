using wormix_core.Controllers.PvP;
using wormix_core.Controllers.Static.Service;
using wormix_core.Handlers;
using wormix_core.Handlers.PvP;
using wormix_core.Handlers.Service;
using wormix_core.Pragmatix.Wormix.Serialization.Client;
using wormix_core.Server;
using wormix_core.Services.Pvp;

namespace wormix_core.Session;

public class PvpSession(TcpServer server) : TcpSession(server)
{
    public uint ProfileId { get; private set; }
    public uint BattleId { get; private set; }
    public bool Reconnecting { get; private set; }
    public uint LastCommandNum { get; private set; }

    public void SetIdentity(uint battleId, uint profileId, bool reconnecting, uint lastCommandNum)
    {
        BattleId = battleId;
        ProfileId = profileId;
        Reconnecting = reconnecting;
        LastCommandNum = lastCommandNum;
    }

    protected override void OnConnected()
    {
        base.OnConnected();
        Console.WriteLine($"[{Id}] {sessionClient} Connected");
    }

    protected override void OnDisconnected()
    {
        base.OnDisconnected();
        PvpBattleManager.Instance.PvpDisconnected(this);
        Console.WriteLine($"[{Id}] {sessionClient} Disconnected");
    }

    protected override Dictionary<uint, GameMessageHandler> GetHandlers()
    {
        PvpRealtimeController controller = new();
        return new()
        {
            { 16, new PingHandler(new PingBinarySerializer(), new PingController(), this) },
            { 17, new PvpRealtimeHandler(new PvpChatMessageBinarySerializer(), controller, this) },
            { 1001, new PvpLoginHandler(new BattleLoginBinarySerializer(), controller, this) },
            { 1006, new PvpRealtimeHandler(new PvpDropPlayerBinarySerializer(), controller, this) },
            { 1007, new PvpRealtimeHandler(new PvpActionExBinarySerializer(), controller, this) },
            { 1014, new PvpRealtimeHandler(new PvpEndTurnBinarySerializer(), controller, this) },
            { 1015, new PvpLoginHandler(new BattleReconnectBinarySerializer(), controller, this) },
            { 1017, new PvpRealtimeHandler(new PvpEndTurnResponseBinarySerializer(), controller, this) },
            { 1018, new PvpRealtimeHandler(new PvpRetryCommandRequestClientBinarySerializer(), controller, this) }
        };
    }

    protected override void OnMessage(Stream dataStream)
    {
        ProcessMessage(dataStream);
    }
}
