using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class GetRatingBinarySerializer : ICommandSerializer
{
    public uint GetCommandId() => 19;

    public void SerializeCommand(ISerializable command, Stream output) { }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header) => new GetRating();
}
