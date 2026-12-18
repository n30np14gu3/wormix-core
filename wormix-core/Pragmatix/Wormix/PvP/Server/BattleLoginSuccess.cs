using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct BattleLoginSuccess : ISerializable
{
    public string SessionId;
    public uint PlayerNum;

    public uint GetSize() => (uint)(3 + SessionId.GetUTF8Length());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(SessionId);
        writer.Write((byte)PlayerNum);
    }
}
