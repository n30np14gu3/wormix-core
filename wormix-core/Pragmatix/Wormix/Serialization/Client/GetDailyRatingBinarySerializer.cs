using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class GetDailyRatingBinarySerializer : ICommandSerializer
{
    public uint GetCommandId() => 54;

    public void SerializeCommand(ISerializable command, Stream output) { }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        return new GetDailyRating { Yesterday = new BinaryReader(input).ReadBoolean() };
    }
}
