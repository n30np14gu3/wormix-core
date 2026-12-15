using wormix_core.Controllers;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Session;

namespace wormix_core.Handlers.Achievements;

public class AchieveLoginHandler(
    ICommandSerializer requestSerializer,
    IGameController controller,
    IGameController getAchievementsController,
    IGameSession session
) : GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if (requestMessage is not AchieveLogin loginRequest)
            return;

        ISerializable result = MessageController.ProcessMessage(loginRequest, Client);
        if (result is AchieveLoginSuccess success)
        {
            ((AchievementsSession)Client).RegisterSession(loginRequest, success);
            Client.SendMessage(success, new AchieveLoginSuccessBinarySerializer());

            if (!loginRequest.SendAchievements)
                return;

            GetAchievements getAchievements = new()
            {
                ProfileId = loginRequest.Id,
                InvestedAwardPoints = 0
            };
            ISerializable achievements = getAchievementsController.ProcessMessage(getAchievements, Client);
            Client.SendMessage(achievements, new GetAchievementsResultBinarySerializer());
        }
        else if (result is AchieveLoginError error)
        {
            Client.SendMessage(error, new AchieveLoginErrorBinarySerializer());
        }
    }
}
