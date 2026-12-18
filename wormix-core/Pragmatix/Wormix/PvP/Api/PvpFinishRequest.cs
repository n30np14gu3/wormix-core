using wormix_core.Pragmatix.Wormix.Messages.Interfaces;

namespace wormix_core.Pragmatix.Wormix.PvP.Api;

public class PvpFinishRequest : ISerializable
{
    public uint BattleId;
    public uint? WinnerId;
    public string Reason = "";

    public uint GetSize() => 0;
    public void Serialize(Stream output) { }
}

public class PvpFinishResponse : ApiResponse
{
    public uint BattleId;
    public uint? WinnerId;
    public List<PvpFinishPlayer> Players = new();
}

public class PvpFinishPlayer
{
    public uint ProfileId;
    public int Outcome;
    public int RatingDelta;
    public int RatingAfter;
    public int MoneyDelta;
}
