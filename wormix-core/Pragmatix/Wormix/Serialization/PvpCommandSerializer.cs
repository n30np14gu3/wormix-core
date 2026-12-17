using wormix_core.Pragmatix.Flox.Secure;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization;

public abstract class PvpCommandSerializer<T>(bool secure = false) : ICommandSerializer where T : ISerializable
{
    public abstract uint GetCommandId();

    public virtual void SerializeCommand(ISerializable command, Stream output)
    {
        if (command is not T result)
            return;

        uint bodySize = result.GetSize();
        byte[] body = new byte[bodySize];
        using (MemoryStream stream = new(body))
            result.Serialize(stream);

        BinaryCommandHeader header = new();
        header.SetCommandId(GetCommandId());
        header.SetLength(bodySize + (secure ? 16u : 0u));
        header.Write(output);
        output.Write(body);
        if (secure)
            output.Write(SerializeSecurityUtils.Secure(body));
    }

    public abstract ISerializable DeserializeCommand(Stream input, ICommandHeader header);
}
