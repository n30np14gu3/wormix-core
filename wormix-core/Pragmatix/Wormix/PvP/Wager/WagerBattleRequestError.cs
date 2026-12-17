using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Wager;

public struct WagerBattleRequestError : ISerializable
{
    public const int Error = 1;
    public const int NotEnoughMoney = 3;

    public int Code;

    public uint GetSize() => 2;

    public void Serialize(Stream output)
    {
        new BinaryWriter(output).WriteUInt16Be((ushort)Code);
    }
}
