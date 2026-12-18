using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public class PvpActionEx : PvpCommand, ISerializable
{
    public uint FirstFrame;
    public uint LastFrame;
    public List<PvpActionFrame> ActionsByFrame = new();

    public ushort GetActionsCount()
    {
        return (ushort)ActionsByFrame.Sum(frame => 2 + frame.Actions.Sum(action => 1 + action.Params.Count));
    }

    public uint GetSize()
    {
        return (uint)(19 + ActionsByFrame.Sum(frame =>
            8 + frame.Actions.Sum(action => 4 + action.Params.Count * 4)));
    }

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(FirstFrame);
        writer.WriteUInt32Be(LastFrame);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt32Be(BattleId);
        writer.Write((byte)PlayerNum);
        writer.WriteUInt16Be(GetActionsCount());
        foreach (PvpActionFrame frame in ActionsByFrame)
        {
            writer.WriteUInt32Be(frame.Frame);
            writer.WriteUInt32Be((uint)frame.Actions.Count);
            foreach (PvpAction action in frame.Actions)
            {
                writer.WriteUInt32Be(action.CommandId);
                foreach (uint parameter in action.Params)
                    writer.WriteUInt32Be(parameter);
            }
        }
    }
}

public class PvpActionFrame
{
    public uint Frame;
    public List<PvpAction> Actions = new();
}

public class PvpAction
{
    public uint CommandId;
    public List<uint> Params = new();
}
