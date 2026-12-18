using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.PvP;

public class BattleRequestController : IGameController
{
    public ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        if (session is not MainServerSession mainSession)
            return null!;

        switch (gameSerializable)
        {
            case BattleRequest request:
                return PvpBattleManager.Instance.RequestFriend(request, mainSession)!;
            case BattleOfferResult response:
                PvpBattleManager.Instance.ProcessFriendOfferResult(response, mainSession);
                return null!;
            case CancelBattle cancel:
                PvpBattleManager.Instance.CancelFriend(cancel, mainSession);
                return null!;
            default:
                return null!;
        }
    }
}
