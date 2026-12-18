using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Structures;

namespace wormix_core.Pragmatix.Wormix.PvP.Wager;

public struct WagerBattleRequestResult : ISerializable
{
    public string Host = "";
    public int Port;
    public uint MapId;
    public UserProfileStructure EnemyProfile = new();
    public UserProfileStructure UserProfile = new();
    public uint FirstPlayerId;
    public int Seed;
    public uint BattleId;
    public List<int> ReagentsForBattle = new();

    public WagerBattleRequestResult()
    {
    }

    public uint GetSize()
    {
        return (uint)(28 + Host.GetUTF8Length() + EnemyProfile.GetSize() + UserProfile.GetSize() + ReagentsForBattle.Count);
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(Host);
        writer.WriteUInt32Be((uint)Port);
        writer.WriteUInt32Be(MapId);
        writer.WriteUInt16Be((ushort)EnemyProfile.GetSize());
        EnemyProfile.Serialize(output);
        writer.WriteUInt16Be((ushort)UserProfile.GetSize());
        UserProfile.Serialize(output);
        writer.WriteUInt32Be(FirstPlayerId);
        writer.WriteUInt32Be((uint)Seed);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt16Be((ushort)ReagentsForBattle.Count);
        foreach (int reagent in ReagentsForBattle)
            writer.Write((byte)reagent);
    }
}
