using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Structures;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct BattleRequestResult() : ISerializable
{
    public const int Agree = 0;
    public const int Disagree = 1;
    public const int Busy = 2;
    public const int EnemyIdNotFound = 3;
    public const int NotOnline = 4;

    public int Result;
    public UserProfileStructure EnemyProfile = new();
    public UserProfileStructure MyProfile = new();
    public uint BattleId;

    public uint GetSize() => Result == Agree
        ? (uint)(10 + EnemyProfile.GetSize() + MyProfile.GetSize())
        : 2u;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)Result);
        if (Result != Agree)
            return;
        writer.WriteUInt16Be((ushort)EnemyProfile.GetSize());
        EnemyProfile.Serialize(output);
        writer.WriteUInt16Be((ushort)MyProfile.GetSize());
        MyProfile.Serialize(output);
        writer.WriteUInt32Be(BattleId);
    }
}
