using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Wager;
using wormix_core.Pragmatix.Wormix.Serialization.Wager;
using wormix_core.Session;

namespace wormix_core.Handlers.PvP;

public class WagerHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        ISerializable? result = MessageController.ProcessMessage(requestMessage!, Client);
        switch (result)
        {
            case WagerBattleRequestResult match:
                Client.SendMessage(match, new WagerBattleRequestResultBinarySerializer());
                break;
            case WagerBattleRequestError error:
                Client.SendMessage(error, new WagerBattleRequestErrorBinarySerializer());
                break;
        }
    }
}
