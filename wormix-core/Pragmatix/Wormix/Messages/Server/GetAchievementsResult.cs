using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct GetAchievementsResult() : ISerializable
{
    public string ProfileId = "";
    public List<byte> AchievementsIndex = new();
    public List<ushort> Achievements = new();
    public int InvestedAwardPoints;
    public bool IsSecure;

    public uint GetSize()
    {
        return (uint)(
            2 + ProfileId.GetUTF8Length()
            + 2 + AchievementsIndex.Count
            + 2 + Achievements.Count * 2
            + 1
        );
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(ProfileId);
        writer.WriteUInt16Be((ushort)AchievementsIndex.Count);
        AchievementsIndex.ForEach(writer.Write);
        writer.WriteUInt16Be((ushort)Achievements.Count);
        Achievements.ForEach(writer.WriteUInt16Be);
        writer.Write((byte)InvestedAwardPoints);
    }
}
