using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct SyncInvestedAwardPointsResult : ISerializable
{
    public int Points;

    public uint GetSize()
    {
        return 1;
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.Write((byte)Points);
    }
}
