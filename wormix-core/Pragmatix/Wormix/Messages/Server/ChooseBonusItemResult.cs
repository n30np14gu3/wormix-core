using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct ChooseBonusItemResult : ISerializable
{
    public int Result;
    public int ItemId;
    public bool IsSecure;

    public uint GetSize()
    {
        return 6;
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)Result);
        writer.WriteUInt32Be((uint)ItemId);
    }
}
