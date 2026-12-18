using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpChatMessageBinarySerializer : PvpCommandSerializer<PvpChatMessage>
{
    public override uint GetCommandId() => 17;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new PvpChatMessage
        {
            Id = reader.ReadUInt32Be(),
            Message = reader.ReadUTF8(),
            BattleId = reader.ReadUInt32Be()
        };
    }
}
