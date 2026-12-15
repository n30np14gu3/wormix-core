using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct AchieveLoginSuccess() : ISerializable
{
    public string SessionId = "";
    public uint LoginTime;
    public bool IsSecure;

    public uint GetSize()
    {
        return (uint)(2 + SessionId.GetUTF8Length() + 4);
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(SessionId);
        writer.WriteUInt32Be(LoginTime);
    }
}
