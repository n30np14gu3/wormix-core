using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP;
using wormix_core.Pragmatix.Wormix.PvP.Client;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class PvpActionExBinarySerializer() : PvpCommandSerializer<PvpActionEx>(true)
{
    public override uint GetCommandId() => 1007;

    public override ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        BinaryReader reader = new(input);
        PvpActionEx result = new()
        {
            FirstFrame = reader.ReadUInt32Be(),
            LastFrame = reader.ReadUInt32Be(),
            TurnNum = reader.ReadUInt16Be(),
            CommandNum = reader.ReadUInt16Be(),
            BattleId = reader.ReadUInt32Be(),
            PlayerNum = reader.ReadByte()
        };

        int count = reader.ReadUInt16Be();
        while (count > 0)
        {
            if (count < 2)
                throw new InvalidDataException("Invalid PvP action frame count");
            count -= 2;
            PvpActionFrame frame = new()
            {
                Frame = reader.ReadUInt32Be()
            };
            uint actionsCount = reader.ReadUInt32Be();
            for (uint i = 0; i < actionsCount; i++)
            {
                PvpAction action = new() { CommandId = reader.ReadUInt32Be() };
                uint paramCount = Actions.ParamCount(action.CommandId);
                count -= 1 + (int)paramCount;
                if (count < 0)
                    throw new InvalidDataException("Invalid PvP action parameter count");
                for (uint j = 0; j < paramCount; j++)
                    action.Params.Add(reader.ReadUInt32Be());
                frame.Actions.Add(action);
            }
            result.ActionsByFrame.Add(frame);
        }

        return result;
    }
}
