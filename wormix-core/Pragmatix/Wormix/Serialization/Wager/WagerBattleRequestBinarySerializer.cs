using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Wager;

namespace wormix_core.Pragmatix.Wormix.Serialization.Wager;

public class WagerBattleRequestBinarySerializer() : PvpCommandSerializer<WagerBattleRequest>(true)
{
    public override uint GetCommandId() => 2005;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        return new WagerBattleRequest
        {
            Host = reader.ReadUTF8(),
            Port = (int)reader.ReadUInt32Be(),
            Wager = (int)reader.ReadUInt32Be(),
            MapId = reader.ReadUInt32Be()
        };
    }
}
