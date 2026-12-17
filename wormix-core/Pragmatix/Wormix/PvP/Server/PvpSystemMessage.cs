using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Server;

public struct PvpSystemMessage : ISerializable
{
    public const int Undefined = -1;
    public const int DroppedByReconnectionTimeout = 1;
    public const int DroppedByCommandTimeout = 2;
    public const int DroppedByResponseTimeout = 3;
    public const int Surrendered = 4;
    public const int Cheater = 5;
    public const int Disconnected = 6;
    public const int Reconnected = 7;
    public const int PlayerLongTimeTurn = 8;

    public int Type;
    public uint ProfileId;

    public uint GetSize() => 6;

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)Type);
        writer.WriteUInt32Be(ProfileId);
    }
}
