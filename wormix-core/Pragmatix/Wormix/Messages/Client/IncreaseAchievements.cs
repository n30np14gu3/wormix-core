using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct IncreaseAchievements() : ISerializable
{
    public string SessionId = "";
    public List<byte> AchievementsIndex = new();
    public List<short> AchievementsRise = new();
    public uint TimeScale;
    public bool IsSecure;

    public uint GetSize()
    {
        return (uint)(
            2 + SessionId.GetUTF8Length()
            + 2 + AchievementsIndex.Count
            + 2 + AchievementsRise.Count * 2
            + 4
        );
    }

    public void Serialize(Stream output)
    {
    }
}
