using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Wager;

namespace wormix_core.Pragmatix.Wormix.Serialization.Wager;

public class WagerBattleRequestErrorBinarySerializer : PvpCommandSerializer<WagerBattleRequestError>
{
    public override uint GetCommandId() => 2008;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header) => null!;
}
