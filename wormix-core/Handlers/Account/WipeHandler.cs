using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Session;

namespace wormix_core.Handlers.Account;

public class WipeHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) : GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if (requestMessage is SendWipeConfirmCode)
        {
            Client.SendMessage(MessageController.ProcessMessage(requestMessage, Client), new SendWipeConfirmCodeResponseBinarySerializer());
            ((MainServerSession)Client).SetWipeRequest();
        }
        
        if (requestMessage is WipeProfile && ((MainServerSession)Client).WipeRequested())
        {
            Client.SendMessage(MessageController.ProcessMessage(requestMessage, Client), new WipeProfileResultBinarySerializer());
            
        }
    }
}