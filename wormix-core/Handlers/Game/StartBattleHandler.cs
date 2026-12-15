using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Session;

namespace wormix_core.Handlers.Game;

public class StartBattleHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if (requestMessage is StartBattle startBattleRequest)
        {
            ISerializable result = MessageController.ProcessMessage(startBattleRequest, Client);
            Client.SendMessage(result, new StartBattleResultBinarySerializer());
        }
    }
}