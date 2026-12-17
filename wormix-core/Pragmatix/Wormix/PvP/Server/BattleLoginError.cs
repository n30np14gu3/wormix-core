using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct BattleLoginError : ISerializable
{
    public const int MaintenanceWork = 0;
    public const int IncorrectKey = 1;
    public const int AlreadyInGame = 2;
    public const int InternalServerError = 3;

    public int Code;

    public uint GetSize() => 4;

    public void Serialize(Stream output)
    {
        new BinaryWriter(output).WriteUInt32Be((uint)Code);
    }
}
