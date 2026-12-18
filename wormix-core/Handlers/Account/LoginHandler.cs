using wormix_core.Controllers;
using wormix_core.Facades;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Server;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Services.Pvp;
using wormix_core.Session;

namespace wormix_core.Handlers.Account;

public class LoginHandler(ICommandSerializer requestSerializer, IGameController controller, IGameSession session) :
    GameMessageHandler(requestSerializer, controller, session)
{
    protected override void Process()
    {
        if(requestMessage is Login loginRequest)
        {
            if (loginRequest.Id == 0)
                throw new ArgumentException("Invalid login struct");


            ISerializable result = MessageController.ProcessMessage(loginRequest, Client);
            if (result is EnterAccount account) //OK
            {
                Cache.InitCache((TcpSession)Client);
                Client.SetToken(account.SessionKey);
                if (Client is MainServerSession mainSession)
                {
                    mainSession.SetProfileId(loginRequest.Id);
                    PvpBattleManager.Instance.MainLoggedIn(mainSession, ref account);
                }
                Client.SendMessage(account, new EnterAccountBinarySerializer());
            }
            else //Error
            {
                if (result is LoginError)
                {
                    Client.SendMessage(result, new LoginErrorBinarySerializer());
                }
            
                //If login error or banned - sleep & close connection 
                Thread.Sleep(5000);
                Client.CloseSession();
            }
        }
    }
}