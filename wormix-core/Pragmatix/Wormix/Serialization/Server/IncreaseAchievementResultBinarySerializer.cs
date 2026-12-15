using wormix_core.Pragmatix.Flox.Secure;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;

namespace wormix_core.Pragmatix.Wormix.Serialization.Server;

public class IncreaseAchievementResultBinarySerializer : ICommandSerializer
{
    public uint GetCommandId()
    {
        return 13004;
    }

    public void SerializeCommand(ISerializable command, Stream output)
    {
        if (command is not IncreaseAchievementResult result)
            return;

        byte[] payload = new byte[result.GetSize()];
        using (MemoryStream stream = new(payload))
            result.Serialize(stream);

        byte[] hash = SerializeSecurityUtils.Secure(payload);
        BinaryCommandHeader header = new();
        header.SetCommandId(GetCommandId());
        header.SetLength((uint)(payload.Length + hash.Length));
        header.Write(output);
        output.Write(payload);
        output.Write(hash);
    }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        return null!;
    }
}
