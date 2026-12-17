using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public class PvpEndTurn : PvpCommand, ISerializable
{
    public List<uint> Eliminated = new();
    public int BattleState;

    public virtual uint GetSize() => (uint)(15 + Eliminated.Count * 4);

    public virtual void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt32Be(BattleId);
        writer.Write((byte)PlayerNum);
        writer.WriteUInt16Be((ushort)Eliminated.Count);
        foreach (uint id in Eliminated)
            writer.WriteUInt32Be(id);
        writer.WriteUInt32Be((uint)BattleState);
    }
}
