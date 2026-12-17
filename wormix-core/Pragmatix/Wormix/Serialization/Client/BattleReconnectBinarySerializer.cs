using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class BattleReconnectBinarySerializer : PvpCommandSerializer<BattleReconnect>
{
    public override uint GetCommandId() => 1015;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        BattleReconnect result = new()
        {
            Id = reader.ReadUInt32Be(),
            AuthKey = reader.ReadUTF8(),
            MainHost = reader.ReadUTF8(),
            MainPort = (int)reader.ReadUInt32Be(),
            BattleId = reader.ReadUInt32Be(),
            TurnNum = reader.ReadUInt16Be(),
            PlayerNum = reader.ReadByte(),
            LastCommandNum = reader.ReadUInt16Be(),
            SocialId = reader.ReadByte()
        };
        return result;
    }
}
