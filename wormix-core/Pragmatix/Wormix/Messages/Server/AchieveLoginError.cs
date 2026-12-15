using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct AchieveLoginError : ISerializable
{
    public int Code;

    public uint GetSize()
    {
        return 4;
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be((uint)Code);
    }
}
