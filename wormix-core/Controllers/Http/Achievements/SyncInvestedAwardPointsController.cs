using wormix_core.Controllers.Http.Attributes;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.Achievements;

[ApiPost("achievements/sync_invested")]
public class SyncInvestedAwardPointsController : HttpGameController
{
    public override ISerializable ProcessMessage(ISerializable gameSerializable, IGameSession? session)
    {
        return PostRequest(gameSerializable, session).ToObject<JObject>()!["data"]!.ToObject<SyncInvestedAwardPointsResult>();
    }
}
