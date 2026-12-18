using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Server;

public class PvpEndBattleBinarySerializer() : PvpCommandSerializer<PvpEndBattle>(true)
{
    public override uint GetCommandId() => 1021;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header) => null!;
}
