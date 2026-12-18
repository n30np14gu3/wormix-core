using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Client;

public struct BattleRequest() : ISerializable
{
    public string Host = "";
    public int Port;

    public uint MapId;

    public int Seed;

    public string EnemyId = "";

    public uint GetSize()
    {
        return (uint)(
            2 + Host.GetUTF8Length() //Host
            + 4 //Port
            + 4 //MapId
            + 4 //Seed
            + 2 + EnemyId.GetUTF8Length() //EnemyId
        );
    }

    public void Serialize(Stream output)
    {
        //Not needed
    }
}
