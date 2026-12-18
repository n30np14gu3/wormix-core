using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Server;

namespace wormix_core.Pragmatix.Wormix.Serialization.Server;

public class BattleLoginSuccessBinarySerializer : PvpCommandSerializer<BattleLoginSuccess>
{
    public override uint GetCommandId() => 2001;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header) => null!;
}
