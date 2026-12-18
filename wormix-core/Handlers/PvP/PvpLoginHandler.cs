using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Server;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Handlers.PvP;

public class PvpLoginHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        ISerializable result = MessageController.ProcessMessage(requestMessage!, Client);
        switch (result)
        {
            case BattleLoginSuccess success:
                Client.SendMessage(success, new BattleLoginSuccessBinarySerializer());
                PvpBattleManager.Instance.AfterLogin((PvpSession)Client);
                break;
            case BattleLoginError error:
                Client.SendMessage(error, new BattleLoginErrorBinarySerializer());
                break;
        }
    }
}
