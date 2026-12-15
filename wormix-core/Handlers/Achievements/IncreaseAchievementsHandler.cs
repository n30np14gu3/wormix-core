using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Session;

namespace wormix_core.Handlers.Achievements;

public class IncreaseAchievementsHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if (requestMessage is not IncreaseAchievements request)
            return;
        if (request.SessionId != Client.GetToken())
            throw new ArgumentException("Achievements session id mismatch");

        Client.SendMessage(MessageController.ProcessMessage(request, Client), new IncreaseAchievementResultBinarySerializer());
    }
}
