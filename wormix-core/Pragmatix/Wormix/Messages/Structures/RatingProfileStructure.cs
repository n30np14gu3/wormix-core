using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Structures;

public struct RatingProfileStructure() : ISerializable
{
    public uint Id;
    public string SocialId = "";
    public int Armor;
    public int Attack;
    public int Level;
    public int Money;
    public int RealMoney;
    public int ReactionRate;
    public int Rating;
    public int GroupCount;
    public int Hat;
    public int DailyRating;

    public uint GetSize() => (uint)(44 + SocialId.GetUTF8Length());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(Id);
        writer.WriteUInt32Be((uint)Armor);
        writer.WriteUInt32Be((uint)Attack);
        writer.WriteUInt32Be((uint)Level);
        writer.WriteUInt32Be((uint)Money);
        writer.WriteUInt32Be((uint)RealMoney);
        writer.WriteUInt32Be((uint)ReactionRate);
        writer.WriteUInt32Be((uint)Rating);
        writer.WriteUInt32Be((uint)GroupCount);
        writer.WriteUInt16Be((ushort)Hat);
        writer.WriteUTF8(SocialId);
        writer.WriteUInt32Be((uint)DailyRating);
    }
}
