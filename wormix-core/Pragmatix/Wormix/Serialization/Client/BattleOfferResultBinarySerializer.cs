using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class BattleOfferResultBinarySerializer : PvpCommandSerializer<BattleOfferResult>
{
    public override uint GetCommandId() => 1003;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new BattleOfferResult
        {
            Result = reader.ReadUInt16Be(),
            EnemyId = reader.ReadUInt32Be(),
            BattleId = reader.ReadUInt32Be()
        };
    }
}
