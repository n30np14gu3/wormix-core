using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Wager;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Controllers.PvP;

public class WagerController : IGameController
{
    public ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        if (session is not MainServerSession mainSession)
            return null!;

        switch (gameSerializable)
        {
            case WagerBattleRequest request:
                return PvpBattleManager.Instance.Enqueue(request, mainSession)!;
            case WagerCancelBattle:
                PvpBattleManager.Instance.Cancel(mainSession.ProfileId);
                return null!;
            default:
                return null!;
        }
    }
}
