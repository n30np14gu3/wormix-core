using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpEndTurnBinarySerializer() : PvpCommandSerializer<PvpEndTurn>(true)
{
    public override uint GetCommandId() => 1014;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        PvpEndTurn result = new()
        {
            TurnNum = reader.ReadUInt16Be(),
            CommandNum = reader.ReadUInt16Be(),
            BattleId = reader.ReadUInt32Be(),
            PlayerNum = reader.ReadByte()
        };
        ReadEliminated(reader, result);
        return result;
    }

    internal static void ReadEliminated(BinaryReader reader, PvpEndTurn result)
    {
        ushort count = reader.ReadUInt16Be();
        for (ushort i = 0; i < count; i++)
            result.Eliminated.Add(reader.ReadUInt32Be());
        result.BattleState = (int)reader.ReadUInt32Be();
    }
}
