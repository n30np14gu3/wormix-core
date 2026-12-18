using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Api;

public abstract class ApiResponse : ISerializable
{
    public uint GetSize() => 0;
    public void Serialize(Stream output) { }
}
