using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct PvpRetryCommandRequestClient : ISerializable
{
    public uint CommandNum;
    public uint TurnNum;
    public uint BattleId;

    public uint GetSize() => 8;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)CommandNum);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.WriteUInt32Be(BattleId);
    }
}
