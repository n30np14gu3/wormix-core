using wormix_core.Controllers.Http.Attributes;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.Game;

[ApiPost("game/end_battle")]
public class EndBattleController : HttpGameController
{
    public override ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        if (gameSerializable is EndBattle { Type: EndBattle.TypePvpGame } endBattle && session is MainServerSession mainSession)
            return PvpBattleManager.Instance.ProcessMainEndBattle(endBattle, mainSession)!;

        PostRequest(gameSerializable, session);
        return null!;
    }
}
