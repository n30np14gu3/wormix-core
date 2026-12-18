using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct PvpDropPlayer : ISerializable
{
    public uint PlayerId;
    public uint BattleId;
    public int Type;

    public uint GetSize() => 12;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(PlayerId);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt32Be((uint)Type);
    }
}
