using wormix_core.Extensions;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Serialization.Client;

public class AchieveLoginBinarySerializer : ICommandSerializer
{
    public uint GetCommandId()
    {
        return 3001;
    }

    public void SerializeCommand(ISerializable command, Stream output)
    {
    }

    public ISerializable DeserializeCommand(Stream input, ICommandHeader header)
    {
        AchieveLogin result = new();
        BinaryReader reader = new(input);
        result.ApplicationId = reader.ReadUTF8();
        result.SocialNetworkId = reader.ReadUTF8();
        result.Id = reader.ReadUTF8();
        result.AuthKey = reader.ReadUTF8();
        result.SendAchievements = reader.ReadBoolean();
        return result;
    }
}
