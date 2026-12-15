using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class IncreaseAchievementsBinarySerializer : ICommandSerializer
{
    public uint GetCommandId()
    {
        return 3003;
    }

    public void SerializeCommand(ISerializable command, Stream output)
    {
    }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        IncreaseAchievements result = new();
        BinaryReader reader = new(input);
        result.SessionId = reader.ReadUTF8();

        ushort indexCount = reader.ReadUInt16Be();
        for (int i = 0; i < indexCount; i++)
            result.AchievementsIndex.Add(reader.ReadByte());

        ushort riseCount = reader.ReadUInt16Be();
        for (int i = 0; i < riseCount; i++)
            result.AchievementsRise.Add((short)reader.ReadUInt16Be());

        result.TimeScale = reader.ReadUInt32Be();
        return result;
    }
}
