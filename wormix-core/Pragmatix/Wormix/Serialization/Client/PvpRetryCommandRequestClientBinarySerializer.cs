using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpRetryCommandRequestClientBinarySerializer() : PvpCommandSerializer<PvpRetryCommandRequestClient>(true)
{
    public override uint GetCommandId() => 1018;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new PvpRetryCommandRequestClient
        {
            CommandNum = reader.ReadUInt16Be(),
            TurnNum = reader.ReadUInt16Be(),
            BattleId = reader.ReadUInt32Be()
        };
    }
}
