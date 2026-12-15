using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct AchieveLogin : ISerializable
{
    public string ApplicationId;
    public string SocialNetworkId;
    public string Id;
    public string AuthKey;
    public bool SendAchievements;

    public uint GetSize()
    {
        return
            (uint)(
                2 + SocialNetworkId.GetUTF8Length()
                + 2 + ApplicationId.GetUTF8Length()
                + 2 + Id.GetUTF8Length()
                + 2 + AuthKey.GetUTF8Length()
                + 1 //SendAchievements
            );
    }

    public void Serialize(Stream output)
    {
        //Nothing
    }
}
