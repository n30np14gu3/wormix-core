using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct IncreaseAchievementResult() : ISerializable
{
    public List<byte> AchievementsIndex = new();
    public List<ushort> AchievementsValues = new();
    public List<byte> ThresholdAchievmensIndex = new();
    public List<ushort> ThresholdAchievmensOldValues = new();
    public uint TimeSequence;
    public int InvestedAwardPoints;

    public uint GetSize()
    {
        return (uint)(
            2 + AchievementsIndex.Count
            + 2 + AchievementsValues.Count * 2
            + 2 + ThresholdAchievmensIndex.Count
            + 2 + ThresholdAchievmensOldValues.Count * 2
            + 4
            + 1
        );
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)AchievementsIndex.Count);
        AchievementsIndex.ForEach(writer.Write);
        writer.WriteUInt16Be((ushort)AchievementsValues.Count);
        AchievementsValues.ForEach(writer.WriteUInt16Be);
        writer.WriteUInt16Be((ushort)ThresholdAchievmensIndex.Count);
        ThresholdAchievmensIndex.ForEach(writer.Write);
        writer.WriteUInt16Be((ushort)ThresholdAchievmensOldValues.Count);
        ThresholdAchievmensOldValues.ForEach(writer.WriteUInt16Be);
        writer.WriteUInt32Be(TimeSequence);
        writer.Write((byte)InvestedAwardPoints);
    }
}
