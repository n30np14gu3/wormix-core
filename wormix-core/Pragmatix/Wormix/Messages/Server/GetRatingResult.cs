using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Structures;

namespace wormix_core.Pragmatix.Wormix.Messages.Server;

public struct GetRatingResult() : ISerializable
{
    public List<RatingProfileStructure> UserProfileStructures = new();

    public uint GetSize() => (uint)(2 + UserProfileStructures.Sum(profile => 2 + profile.GetSize()));

    public void Serialize(Stream output)
    {
        BinaryWriter writer = new(output);
        writer.WriteUInt16Be((ushort)UserProfileStructures.Count);
        foreach (RatingProfileStructure profile in UserProfileStructures)
        {
            writer.WriteUInt16Be((ushort)profile.GetSize());
            profile.Serialize(output);
        }
    }
}
