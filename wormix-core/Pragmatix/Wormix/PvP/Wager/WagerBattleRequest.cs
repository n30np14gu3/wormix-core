using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Wager;

public struct WagerBattleRequest : ISerializable
{
    public string Host = "";
    public int Port;
    public int Wager;
    public uint MapId;

    public WagerBattleRequest()
    {
    }

    public uint GetSize() => (uint)(14 + Host.GetUTF8Length());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(Host);
        writer.WriteUInt32Be((uint)Port);
        writer.WriteUInt32Be((uint)Wager);
        writer.WriteUInt32Be(MapId);
    }
}
