using wormix_core.Controllers.Http.Attributes;
using wormix_core.Facades;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Session;

namespace wormix_core.Controllers.Http.Account;

[ApiPost("login")]
public class LoginController : HttpGameController
{
    public override ISerializable ProcessMessage(ISerializable gameSerializable, TcpSession? session)
    {
        JObject result = PostRequest(gameSerializable, session).ToObject<JObject>()!;
        switch (result["type"]!.ToString())
        {
            case "EnterAccount":
                if (!string.IsNullOrWhiteSpace(result["old_session"]?.ToString()))
                {
                    session!.Server.UnregisterSession(Guid.Parse(result["old_session"]!.ToString()));
                }
                return result["data"]!.ToObject<EnterAccount>();
            case "LoginError":
                return result["data"]!.ToObject<LoginError>();
                
        }
        
        return new LoginError
        {
            Result = LoginError.InternalServerError
        };
    }
}