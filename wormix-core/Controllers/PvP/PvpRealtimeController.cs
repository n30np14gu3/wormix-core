using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Controllers.PvP;

public class PvpRealtimeController : IGameController
{
    public ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        if (session is not PvpSession pvpSession)
            return null!;

        switch (gameSerializable)
        {
            case BattleLogin login:
                return PvpBattleManager.Instance.Login(login, pvpSession);
            case BattleReconnect reconnect:
                return PvpBattleManager.Instance.Reconnect(reconnect, pvpSession);
            default:
                PvpBattleManager.Instance.ProcessRealtime(gameSerializable, pvpSession);
                return null!;
        }
    }
}
