using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Session;

namespace wormix_core.Handlers.Info;

public class GetWhoPumpedReactionHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if (requestMessage is GetWhoPumpedReaction)
        {
            Client.SendMessage(MessageController.ProcessMessage(requestMessage, Client), new WhoPumpedReactionResultBinarySerializer());
        }
    }
}