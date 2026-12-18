using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpDropPlayerBinarySerializer() : PvpCommandSerializer<PvpDropPlayer>(true)
{
    public override uint GetCommandId() => 1006;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new PvpDropPlayer
        {
            PlayerId = reader.ReadUInt32Be(),
            BattleId = reader.ReadUInt32Be(),
            Type = (int)reader.ReadUInt32Be()
        };
    }
}
