using wormix_core.Pragmatix.Wormix.Messages.Structures;
using wormix_core.Pragmatix.Wormix.PvP.Client;
using wormix_core.Pragmatix.Wormix.PvP.Server;
using wormix_core.Session;

namespace wormix_core.Services.Pvp;

internal sealed class PvpBattleState
{
    public required uint BattleId { get; init; }
    public required int Wager { get; init; }
    public required uint MapId { get; init; }
    public required int Seed { get; init; }
    public required uint FirstPlayerId { get; init; }
    public required string Host { get; init; }
    public required int Port { get; init; }
    public required List<int> Reagents { get; init; }
    public required List<PvpPlayerState> Players { get; init; }
    public uint ActivePlayerId;
    public uint TurnNum = 1;
    public uint LastCommandNum;
    public bool Finished;
    public Timer? OfferTimer;
    public PvpEndTurn? EndTurn;
    public PvpEndTurnResponse? EndTurnResponse;
    public PvpStartTurn? CurrentStartTurn;

    public PvpPlayerState Other(uint profileId) => Players.First(player => player.ProfileId != profileId);
}

internal sealed class PvpPlayerState
{
    public required uint ProfileId { get; init; }
    public required int PlayerNum { get; init; }
    public required MainServerSession MainSession { get; init; }
    public required UserProfileStructure Profile { get; init; }
    public PvpSession? PvpSession;
    public Timer? ReconnectTimer;
    public DateTime? DisconnectedAt;
    public List<PvpActionEx> Commands = new();
}

internal sealed class PvpQueueEntry
{
    public required uint ProfileId { get; init; }
    public required MainServerSession MainSession { get; init; }
    public required Pragmatix.Wormix.PvP.Wager.WagerBattleRequest Request { get; init; }
    public DateTime EnqueuedAt = DateTime.UtcNow;
}
