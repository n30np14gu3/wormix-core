using wormix_core.Extensions;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public class PvpEndTurnResponse : PvpEndTurn
{
    public override uint GetSize() => (uint)(14 + Eliminated.Count * 4);

    public override void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt16Be((ushort)Eliminated.Count);
        foreach (uint id in Eliminated)
            writer.WriteUInt32Be(id);
        writer.WriteUInt32Be((uint)BattleState);
    }
}
