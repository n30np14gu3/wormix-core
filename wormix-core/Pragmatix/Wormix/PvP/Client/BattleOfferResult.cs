using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct BattleOfferResult : ISerializable
{
    public const int Agree = 0;
    public const int Disagree = 1;
    public const int Busy = 2;

    public int Result;
    public uint EnemyId;
    public uint BattleId;

    public uint GetSize() => 10;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)Result);
        writer.WriteUInt32Be(EnemyId);
        writer.WriteUInt32Be(BattleId);
    }
}
