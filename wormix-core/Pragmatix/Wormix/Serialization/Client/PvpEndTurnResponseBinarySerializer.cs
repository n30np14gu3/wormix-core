using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpEndTurnResponseBinarySerializer() : PvpCommandSerializer<PvpEndTurnResponse>(true)
{
    public override uint GetCommandId() => 1017;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        PvpEndTurnResponse result = new()
        {
            TurnNum = reader.ReadUInt16Be(),
            CommandNum = reader.ReadUInt16Be(),
            BattleId = reader.ReadUInt32Be()
        };
        PvpEndTurnBinarySerializer.ReadEliminated(reader, result);
        return result;
    }
}
