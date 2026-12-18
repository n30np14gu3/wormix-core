using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct PvpChatMessage(uint id = 0, uint battleId = 0, string message = "") : ISerializable
{
    public uint Id = id;
    public uint BattleId = battleId;
    public string Message = message;

    public uint GetSize() => (uint)(10 + Message.GetUTF8Length());

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt32Be(Id);
        writer.WriteUTF8(Message);
        writer.WriteUInt32Be(BattleId);
    }
}
