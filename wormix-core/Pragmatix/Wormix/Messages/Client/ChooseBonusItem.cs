using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct ChooseBonusItem : ISerializable
{
    public int ItemId;
    public bool IsSecure;

    public uint GetSize()
    {
        return 4;
    }

    public void Serialize(Stream output)
    {
    }
}
