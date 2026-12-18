using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct BattleReconnect : ISerializable
{
    public uint Id;
    public string AuthKey = "";
    public string MainHost = "";
    public int MainPort;
    public uint BattleId;
    public uint TurnNum;
    public uint PlayerNum;
    public uint LastCommandNum;
    public byte SocialId;

    public BattleReconnect()
    {
    }

    public uint GetSize() => (uint)(22 + AuthKey.GetUTF8Length() + MainHost.GetUTF8Length());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(Id);
        writer.WriteUTF8(AuthKey);
        writer.WriteUTF8(MainHost);
        writer.WriteUInt32Be((uint)MainPort);
        writer.WriteUInt32Be(BattleId);
        writer.WriteUInt16Be((ushort)TurnNum);
        writer.Write((byte)PlayerNum);
        writer.WriteUInt16Be((ushort)LastCommandNum);
        writer.Write(SocialId);
    }
}
