using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class CancelBattleBinarySerializer : PvpCommandSerializer<CancelBattle>
{
    public override uint GetCommandId() => 1004;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new CancelBattle
        {
            SenderId = reader.ReadUInt32Be(),
            EnemyId = reader.ReadUInt32Be()
        };
    }
}
