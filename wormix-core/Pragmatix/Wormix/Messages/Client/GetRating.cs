using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct GetRating : ISerializable
{
    public uint GetSize() => 0;
    public void Serialize(Stream output) { }
}
