using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.Messages.Client;

public struct GetDailyRating : ISerializable
{
    public bool Yesterday;

    public uint GetSize() => 1;
    public void Serialize(Stream output) => new BinaryWriter(output).Write(Yesterday);
}
