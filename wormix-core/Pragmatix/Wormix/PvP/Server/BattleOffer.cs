using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Structures;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct BattleOffer() : ISerializable
{
    public string Host = "";
    public int Port;
    public uint MapId;
    public int Seed;
    public UserProfileStructure EnemyProfile = new();
    public UserProfileStructure MyProfile = new();
    public uint BattleId;

    public uint GetSize() => (uint)(22 + Host.GetUTF8Length() + EnemyProfile.GetSize() + MyProfile.GetSize());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUTF8(Host);
        writer.WriteUInt32Be((uint)Port);
        writer.WriteUInt32Be(MapId);
        writer.WriteUInt32Be((uint)Seed);
        writer.WriteUInt16Be((ushort)EnemyProfile.GetSize());
        EnemyProfile.Serialize(output);
        writer.WriteUInt16Be((ushort)MyProfile.GetSize());
        MyProfile.Serialize(output);
        writer.WriteUInt32Be(BattleId);
    }
}
