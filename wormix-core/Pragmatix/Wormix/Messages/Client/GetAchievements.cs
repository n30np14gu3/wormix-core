using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct GetAchievements() : ISerializable
{
    public string ProfileId = "";
    public int InvestedAwardPoints;
    public bool IsSecure;

    public uint GetSize()
    {
        return (uint)(2 + ProfileId.GetUTF8Length() + 1);
    }

    public void Serialize(Stream output)
    {
    }
}
