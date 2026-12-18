using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Flox.Serialization.Internals;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Server;

namespace wormix_core.Pragmatix.Wormix.Serialization.Server;

public class GetRatingResultBinarySerializer : ICommandSerializer
{
    public uint GetCommandId() => 10019;

    public void SerializeCommand(ISerializable command, Stream output)
    {
        if (command is not GetRatingResult result)
            return;

        BinaryCommandHeader header = new();
        header.SetCommandId(GetCommandId());
        header.SetLength(result.GetSize());
        header.Write(output);
        result.Serialize(output);
    }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header) => null!;
}
