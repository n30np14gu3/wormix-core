using wormix_core.Controllers.Http.Attributes;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Api;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.PvP;

[ApiPost("pvp/end_battle")]
public class PvpEndBattleController : HttpGameController
{
    public override ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        return PostRequest(gameSerializable, session)["data"]!.ToObject<PvpInventoryResponse>()!;
    }
}
