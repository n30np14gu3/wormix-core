using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct PvpStartTurn : ISerializable
{
    public uint BattleId;
    public uint ProfileId;
    public uint TurnNum;
    public uint CommandNum;
    public List<uint> DroppedIds = new();

    public PvpStartTurn()
    {
    }

    public uint GetSize() => (uint)(14 + DroppedIds.Count * 4);

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt32Be(ProfileId);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt16Be((ushort)DroppedIds.Count);
        foreach (uint id in DroppedIds)
            writer.WriteUInt32Be(id);
    }
}
