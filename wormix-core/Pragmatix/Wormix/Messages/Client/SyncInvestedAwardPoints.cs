using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct SyncInvestedAwardPoints() : ISerializable
{
    public string SessionKey = "";

    public uint GetSize()
    {
        return (uint)(2 + SessionKey.GetUTF8Length());
    }

    public void Serialize(Stream output)
    {
    }
}
