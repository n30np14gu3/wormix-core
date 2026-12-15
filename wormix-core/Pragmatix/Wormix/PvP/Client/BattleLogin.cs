using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct BattleLogin() : ISerializable
{
    public uint Id;
    public bool FirstTurn;

    public string AuthKey = "";
    public List<uint> EnemyIds = new();

    public string MainHost = "";
    public int MainPort;

    public uint BattleId;

    public byte SocialId;

    public uint GetSize()
    {
        return (uint)(
            4 //Id
            + 1 //FirstTurn
            + 2 + AuthKey.GetUTF8Length() //AuthKey
            + 2 + EnemyIds.Count * 4 //EnemyIds
            + 2 + MainHost.GetUTF8Length() //MainHost
            + 4 //MainPort
            + 4 //BattleId
            + 1 //SocialId
        );
    }

    public void Serialize(Stream output)
    {
        //Not needed
    }
}
