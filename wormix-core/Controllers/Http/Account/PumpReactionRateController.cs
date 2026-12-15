using wormix_core.Controllers.Http.Attributes;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.Account;

[ApiPost("house/pump_reaction")]
public class PumpReactionRateController : HttpGameController
{
    public override ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        JObject result = PostRequest(gameSerializable, session).ToObject<JObject>()!;
        return result["data"]!.ToObject<PumpReactionTheHouseResult>();
    }
}