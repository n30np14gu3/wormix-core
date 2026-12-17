using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Api;

public class PvpLoginRequest : ISerializable
{
    public uint ProfileId;
    public uint BattleId;
    public string AuthKey = "";

    public uint GetSize() => 0;
    public void Serialize(Stream output) { }
}

public class PvpLoginResponse : ApiResponse
{
    public bool Allowed;
}
