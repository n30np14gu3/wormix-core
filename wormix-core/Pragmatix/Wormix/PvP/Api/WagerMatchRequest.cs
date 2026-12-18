using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Structures;

namespace wormix_core.Pragmatix.Wormix.PvP.Api;

public class WagerMatchRequest : ISerializable
{
    public uint RequesterId;
    public List<uint> CandidateIds = new();
    public int Wager;
    public uint MapId;
    public int Seed;
    public bool FirstPlayerIsRequester;

    public uint GetSize() => 0;
    public void Serialize(Stream output) { }
}

public class WagerMatchResponse : ApiResponse
{
    public bool Matched;
    public int ErrorCode;
    public uint BattleId;
    public int Seed;
    public uint FirstPlayerId;
    public List<int> ReagentsForBattle = new();
    public List<WagerMatchPlayer> Players = new();
}

public class WagerMatchPlayer
{
    public uint ProfileId;
    public UserProfileStructure Profile;
}
