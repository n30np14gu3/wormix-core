using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public class CancelBattle : ISerializable
{
    public uint SenderId;
    public uint EnemyId;

    public uint GetSize() => 8;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(SenderId);
        writer.WriteUInt32Be(EnemyId);
    }
}
