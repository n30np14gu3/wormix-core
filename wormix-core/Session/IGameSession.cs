using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Session;

public interface IGameSession
{
    Guid GetSessionId();
    string GetToken();
    string SetToken(string token);
    void SendMessage(byte[] message);
    void SendMessage(ISerializable message, ICommandSerializer serializer);
    void CloseSession();
    void UnregisterSession(Guid sessionId);
}
