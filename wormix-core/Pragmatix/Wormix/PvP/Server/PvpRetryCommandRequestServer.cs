using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct PvpRetryCommandRequestServer : ISerializable
{
    public uint BattleId;
    public List<short> CommandNums = new();
    public uint TurnNum;

    public PvpRetryCommandRequestServer()
    {
    }

    public uint GetSize() => (uint)(8 + CommandNums.Count * 2);

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt16Be((ushort)CommandNums.Count);
        foreach (short commandNum in CommandNums)
            writer.WriteUInt16Be((ushort)commandNum);
        writer.WriteUInt16Be((ushort)TurnNum);
    }
}
