using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Wager;

public struct WagerCancelBattle : ISerializable
{
    public uint GetSize() => 0;

    public void Serialize(Stream output)
    {
    }
}
