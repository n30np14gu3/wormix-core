using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class ChooseBonusItemBinarySerializer : ICommandSerializer
{
    public uint GetCommandId()
    {
        return 3005;
    }

    public void SerializeCommand(ISerializable command, Stream output)
    {
    }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        ChooseBonusItem result = new();
        BinaryReader reader = new(input);
        result.ItemId = (int)reader.ReadUInt32Be();
        return result;
    }
}
