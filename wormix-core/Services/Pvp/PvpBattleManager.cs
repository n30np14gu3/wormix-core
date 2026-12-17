using System.Diagnostics.CodeAnalysis;
using Serilog;
using StackExchange.Redis;
using wormix_core.Controllers.Http.PvP;
using wormix_core.Pragmatix.Flox.Serialization.Interfaces;
using wormix_core.Pragmatix.Wormix.Messages.Client;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Pragmatix.Wormix.PvP.Api;
using wormix_core.Pragmatix.Wormix.PvP.Client;
using wormix_core.Pragmatix.Wormix.PvP.Server;
using wormix_core.Pragmatix.Wormix.PvP.Wager;
using wormix_core.Pragmatix.Wormix.Serialization.Client;
using wormix_core.Pragmatix.Wormix.Serialization.Server;
using wormix_core.Pragmatix.Wormix.Serialization.Wager;
using wormix_core.Session;

namespace wormix_core.Services.Pvp;

public sealed class PvpBattleManager
{
    public static PvpBattleManager Instance { get; } = new();

    private readonly object _sync = new();
    private readonly Dictionary<uint, PvpQueueEntry> _queue = new();
    private readonly Dictionary<uint, PvpBattleState> _battles = new();
    private readonly Random _random = new();
    private readonly WagerMatchController _matchController = new();
    private readonly PvpLoginController _loginController = new();
    private readonly PvpFinishController _finishController = new();
    private readonly PvpEndBattleController _endBattleController = new();
    private ConnectionMultiplexer? _redisConnection;
    private IDatabase? _redis;

    private PvpBattleManager()
    {
    }

    public ISerializable? Enqueue(WagerBattleRequest request, MainServerSession session)
    {
        uint profileId = session.ProfileId;
        if (profileId == 0)
            return Error(WagerBattleRequestError.Error);

        lock (_sync)
        {
            if (_battles.Values.Any(battle => !battle.Finished && battle.Players.Any(player => player.ProfileId == profileId)))
                return Error(WagerBattleRequestError.Error);

            RemoveQueueNoLock(profileId);
            List<uint> candidateIds = _queue.Values
                .Where(entry => entry.Request.Wager == request.Wager)
                .OrderBy(entry => entry.EnqueuedAt)
                .Select(entry => entry.ProfileId)
                .ToList();

            WagerMatchResponse response = (WagerMatchResponse)_matchController.ProcessMessage(new WagerMatchRequest
            {
                RequesterId = profileId,
                CandidateIds = candidateIds,
                Wager = request.Wager,
                MapId = request.MapId,
                Seed = _random.Next(1000),
                FirstPlayerIsRequester = _random.Next(2) == 0
            }, session);

            if (!response.Matched)
            {
                if (response.ErrorCode != 0)
                    return Error(response.ErrorCode);

                PvpQueueEntry entry = new()
                {
                    ProfileId = profileId,
                    MainSession = session,
                    Request = request
                };
                _queue[profileId] = entry;
                PersistQueue(entry);
                Log.Information("PvP queue joined: ProfileId={ProfileId}, Wager={Wager}, MapId={MapId}, Waiting={Waiting}",
                    profileId, request.Wager, request.MapId, _queue.Count);
                return null;
            }

            if (response.Players.Count != 2)
                return Error(WagerBattleRequestError.Error);

            WagerMatchPlayer opponentMatch = response.Players.First(player => player.ProfileId != profileId);
            if (!_queue.TryGetValue(opponentMatch.ProfileId, out PvpQueueEntry? opponentEntry))
                return Error(WagerBattleRequestError.Error);

            PvpBattleState battle = new()
            {
                BattleId = response.BattleId,
                Wager = request.Wager,
                MapId = request.MapId,
                Seed = response.Seed,
                FirstPlayerId = response.FirstPlayerId,
                Host = request.Host,
                Port = request.Port,
                Reagents = response.ReagentsForBattle,
                ActivePlayerId = response.FirstPlayerId,
                Players = response.Players.Select(player => new PvpPlayerState
                {
                    ProfileId = player.ProfileId,
                    PlayerNum = player.ProfileId == response.FirstPlayerId ? 0 : 1,
                    MainSession = player.ProfileId == profileId ? session : opponentEntry.MainSession,
                    Profile = player.Profile,
                    DisconnectedAt = DateTime.UtcNow
                }).ToList()
            };

            _battles.Add(battle.BattleId, battle);
            RemoveQueueNoLock(profileId);
            RemoveQueueNoLock(opponentMatch.ProfileId);
            foreach (PvpPlayerState player in battle.Players)
                ScheduleTimeoutNoLock(battle, player);
            PersistBattle(battle);

            Log.Information(
                "PvP matched: BattleId={BattleId}, Wager={Wager}, Players={Players}, FirstPlayerId={FirstPlayerId}, MapId={MapId}, Seed={Seed}, Reagents={Reagents}",
                battle.BattleId, battle.Wager, battle.Players.Select(player => player.ProfileId).ToArray(),
                battle.FirstPlayerId, battle.MapId, battle.Seed, battle.Reagents.ToArray());

            try
            {
                PvpPlayerState opponent = battle.Other(profileId);
                opponent.MainSession.SendMessage(BuildWagerResult(battle, opponent), new WagerBattleRequestResultBinarySerializer());
            }
            catch (Exception exception)
            {
                Log.Error(exception, "PvP match delivery failed: BattleId={BattleId}", battle.BattleId);
                FinishBattleNoLock(battle, null, "init_failed", true);
                return Error(WagerBattleRequestError.Error);
            }

            return BuildWagerResult(battle, battle.Players.First(player => player.ProfileId == profileId));
        }
    }

    public void Cancel(uint profileId)
    {
        lock (_sync)
        {
            if (_queue.Remove(profileId))
            {
                DeleteQueue(profileId);
                Log.Information("PvP queue cancelled: ProfileId={ProfileId}", profileId);
            }
        }
    }

    public ISerializable Login(BattleLogin request, PvpSession session)
    {
        return LoginInternal(request.Id, request.BattleId, request.AuthKey, 0, false, session);
    }

    public ISerializable Reconnect(BattleReconnect request, PvpSession session)
    {
        return LoginInternal(request.Id, request.BattleId, request.AuthKey, request.LastCommandNum, true, session);
    }

    public void AfterLogin(PvpSession session)
    {
        lock (_sync)
        {
            if (!_battles.TryGetValue(session.BattleId, out PvpBattleState? battle) || battle.Finished)
                return;
            PvpPlayerState player = battle.Players.First(item => item.ProfileId == session.ProfileId);
            if (!ReferenceEquals(player.PvpSession, session))
                return;

            PvpPlayerState opponent = battle.Other(player.ProfileId);
            if (session.Reconnecting)
                SendSystem(opponent, PvpSystemMessage.Reconnected, player.ProfileId);

            if (battle.CurrentStartTurn.HasValue && battle.TurnNum > 1)
                Send(session, battle.CurrentStartTurn.Value, new PvpStartTurnBinarySerializer());

            uint lastCommand = session.Reconnecting ? session.LastCommandNum : (battle.TurnNum == 1 ? 0u : 1u);
            foreach (PvpActionEx command in opponent.Commands.Where(command => command.CommandNum > lastCommand).OrderBy(command => command.CommandNum))
                Send(session, command, new PvpActionExBinarySerializer());

            if (battle.EndTurn != null && battle.ActivePlayerId == opponent.ProfileId && battle.EndTurn.CommandNum > lastCommand)
                Send(session, battle.EndTurn, new PvpEndTurnBinarySerializer());

            Log.Information("PvP player ready: BattleId={BattleId}, ProfileId={ProfileId}, Reconnect={Reconnect}, LastCommand={LastCommand}",
                battle.BattleId, player.ProfileId, session.Reconnecting, lastCommand);
            PersistBattle(battle);
            TryCompleteTurnNoLock(battle);
        }
    }

    public void ProcessRealtime(ISerializable message, PvpSession session)
    {
        lock (_sync)
        {
            switch (message)
            {
                case PvpActionEx action:
                    HandleAction(action, session);
                    break;
                case PvpEndTurnResponse response:
                    HandleEndTurnResponse(response, session);
                    break;
                case PvpEndTurn endTurn:
                    HandleEndTurn(endTurn, session);
                    break;
                case PvpRetryCommandRequestClient retry:
                    HandleRetry(retry, session);
                    break;
                case PvpDropPlayer drop:
                    HandleDrop(drop, session);
                    break;
                case PvpChatMessage chat:
                    HandleChat(chat, session);
                    break;
            }
        }
    }

    public PvpInventoryResponse? ProcessMainEndBattle(EndBattle request, MainServerSession session)
    {
        lock (_sync)
        {
            uint battleId = (uint)request.BattleId;
            if (!_battles.TryGetValue(battleId, out PvpBattleState? battle))
            {
                Log.Warning("PvP main EndBattle for unknown battle: BattleId={BattleId}, ProfileId={ProfileId}", battleId, session.ProfileId);
                return null;
            }

            PvpPlayerState? player = battle.Players.FirstOrDefault(item => item.ProfileId == session.ProfileId);
            if (player == null)
                return null;

            if (!battle.Finished)
            {
                int outcome = request.Result - request.BattleId;
                if (outcome == -1)
                {
                    FinishBattleNoLock(battle, battle.Other(player.ProfileId).ProfileId, "client_loss", false);
                }
                else if (outcome == 0)
                {
                    FinishBattleNoLock(battle, null, "desync", true);
                }
                else
                {
                    Log.Warning("PvP early client victory ignored: BattleId={BattleId}, ProfileId={ProfileId}", battleId, player.ProfileId);
                    return null;
                }
            }

            PvpInventoryResponse response = (PvpInventoryResponse)_endBattleController.ProcessMessage(request, session);
            Log.Information("PvP inventory processed: BattleId={BattleId}, ProfileId={ProfileId}, Weapons={Weapons}, Reagents={Reagents}, AlreadyProcessed={AlreadyProcessed}",
                battleId, player.ProfileId, request.Items.Count, request.CollectedReagents.ToArray(), response.AlreadyProcessed);
            return response;
        }
    }

    public void MainDisconnected(MainServerSession session)
    {
        if (session.ProfileId == 0)
            return;
        Cancel(session.ProfileId);
    }

    public void PvpDisconnected(PvpSession session)
    {
        if (session.ProfileId == 0 || session.BattleId == 0)
            return;

        lock (_sync)
        {
            if (!_battles.TryGetValue(session.BattleId, out PvpBattleState? battle) || battle.Finished)
                return;
            PvpPlayerState player = battle.Players.First(item => item.ProfileId == session.ProfileId);
            if (!ReferenceEquals(player.PvpSession, session))
                return;

            player.PvpSession = null;
            player.DisconnectedAt = DateTime.UtcNow;
            ScheduleTimeoutNoLock(battle, player);
            SendSystem(battle.Other(player.ProfileId), PvpSystemMessage.Disconnected, player.ProfileId);
            Log.Information("PvP player disconnected: BattleId={BattleId}, ProfileId={ProfileId}, TimeoutSeconds={TimeoutSeconds}",
                battle.BattleId, player.ProfileId, Config.PvpConfig.ReconnectTimeoutSeconds);
            PersistBattle(battle);
        }
    }

    private ISerializable LoginInternal(uint profileId, uint battleId, string authKey, uint lastCommand, bool reconnect, PvpSession session)
    {
        lock (_sync)
        {
            if (!_battles.TryGetValue(battleId, out PvpBattleState? battle) || battle.Finished)
                return new BattleLoginError { Code = BattleLoginError.InternalServerError };
            PvpPlayerState? player = battle.Players.FirstOrDefault(item => item.ProfileId == profileId);
            if (player == null)
                return new BattleLoginError { Code = BattleLoginError.IncorrectKey };
            if (!reconnect && player.PvpSession != null)
                return new BattleLoginError { Code = BattleLoginError.AlreadyInGame };

            PvpLoginResponse response = (PvpLoginResponse)_loginController.ProcessMessage(new PvpLoginRequest
            {
                ProfileId = profileId,
                BattleId = battleId,
                AuthKey = authKey
            }, player.MainSession);
            if (!response.Allowed)
                return new BattleLoginError { Code = BattleLoginError.IncorrectKey };

            PvpSession? previous = player.PvpSession;
            player.PvpSession = session;
            player.ReconnectTimer?.Dispose();
            player.ReconnectTimer = null;
            player.DisconnectedAt = null;
            session.SetIdentity(battleId, profileId, reconnect, lastCommand);
            if (previous != null && !ReferenceEquals(previous, session))
                previous.CloseSession();

            PersistBattle(battle);
            return new BattleLoginSuccess
            {
                SessionId = battleId.ToString(),
                PlayerNum = (uint)player.PlayerNum
            };
        }
    }

    private void HandleAction(PvpActionEx action, PvpSession session)
    {
        if (!TryGetPlayer(session, action.BattleId, out PvpBattleState? battle, out PvpPlayerState? player) ||
            action.TurnNum != battle.TurnNum || action.PlayerNum != player.PlayerNum)
            return;

        if (player.Commands.All(command => command.CommandNum != action.CommandNum))
            player.Commands.Add(action);
        battle.LastCommandNum = Math.Max(battle.LastCommandNum, action.CommandNum);
        PvpPlayerState opponent = battle.Other(player.ProfileId);
        Send(opponent.PvpSession, action, new PvpActionExBinarySerializer());
        Log.Debug("PvP action: BattleId={BattleId}, Turn={Turn}, Command={Command}, Player={ProfileId}, Frames={FirstFrame}-{LastFrame}, FramePackets={Frames}",
            battle.BattleId, action.TurnNum, action.CommandNum, player.ProfileId, action.FirstFrame, action.LastFrame, action.ActionsByFrame.Count);
        PersistBattle(battle);
    }

    private void HandleEndTurn(PvpEndTurn endTurn, PvpSession session)
    {
        if (!TryGetPlayer(session, endTurn.BattleId, out PvpBattleState? battle, out PvpPlayerState? player) ||
            endTurn.TurnNum != battle.TurnNum || battle.ActivePlayerId != player.ProfileId || endTurn.PlayerNum != player.PlayerNum)
            return;

        battle.EndTurn = endTurn;
        battle.LastCommandNum = Math.Max(battle.LastCommandNum, endTurn.CommandNum);
        Send(battle.Other(player.ProfileId).PvpSession, endTurn, new PvpEndTurnBinarySerializer());
        Log.Information("PvP end turn: BattleId={BattleId}, Turn={Turn}, Command={Command}, Player={ProfileId}, Eliminated={Eliminated}, State={State}",
            battle.BattleId, endTurn.TurnNum, endTurn.CommandNum, player.ProfileId, endTurn.Eliminated.ToArray(), endTurn.BattleState);
        TryCompleteTurnNoLock(battle);
    }

    private void HandleEndTurnResponse(PvpEndTurnResponse response, PvpSession session)
    {
        if (!TryGetPlayer(session, response.BattleId, out PvpBattleState? battle, out PvpPlayerState? player) ||
            response.TurnNum != battle.TurnNum || battle.ActivePlayerId == player.ProfileId)
            return;

        battle.EndTurnResponse = response;
        battle.LastCommandNum = Math.Max(battle.LastCommandNum, response.CommandNum);
        Log.Information("PvP end turn response: BattleId={BattleId}, Turn={Turn}, Command={Command}, Player={ProfileId}, Eliminated={Eliminated}, State={State}",
            battle.BattleId, response.TurnNum, response.CommandNum, player.ProfileId, response.Eliminated.ToArray(), response.BattleState);
        TryCompleteTurnNoLock(battle);
    }

    private void TryCompleteTurnNoLock(PvpBattleState battle)
    {
        if (battle.Finished || battle.EndTurn == null || battle.EndTurnResponse == null)
            return;

        PvpEndTurn endTurn = battle.EndTurn;
        PvpEndTurnResponse response = battle.EndTurnResponse;
        List<uint> eliminated = endTurn.Eliminated.Union(response.Eliminated).ToList();
        if (endTurn.BattleState != response.BattleState)
        {
            Log.Warning("PvP desync: BattleId={BattleId}, Turn={Turn}, ActiveState={ActiveState}, PassiveState={PassiveState}",
                battle.BattleId, battle.TurnNum, endTurn.BattleState, response.BattleState);
            FinishBattleNoLock(battle, null, "desync", true);
            return;
        }

        List<PvpPlayerState> dropped = battle.Players.Where(player => eliminated.Contains(player.ProfileId)).ToList();
        if (dropped.Count == battle.Players.Count)
        {
            FinishBattleNoLock(battle, null, "draw", false);
            return;
        }
        if (dropped.Count == 1)
        {
            FinishBattleNoLock(battle, battle.Other(dropped[0].ProfileId).ProfileId, "elimination", false);
            return;
        }

        uint previousActive = battle.ActivePlayerId;
        battle.ActivePlayerId = battle.Other(previousActive).ProfileId;
        battle.TurnNum++;
        battle.EndTurn = null;
        battle.EndTurnResponse = null;
        foreach (PvpPlayerState player in battle.Players)
            player.Commands.Clear();

        battle.CurrentStartTurn = new PvpStartTurn
        {
            BattleId = battle.BattleId,
            ProfileId = battle.ActivePlayerId,
            TurnNum = battle.TurnNum,
            CommandNum = battle.LastCommandNum,
            DroppedIds = eliminated
        };
        foreach (PvpPlayerState player in battle.Players)
            Send(player.PvpSession, battle.CurrentStartTurn.Value, new PvpStartTurnBinarySerializer());

        Log.Information("PvP start turn: BattleId={BattleId}, Turn={Turn}, ActivePlayerId={ActivePlayerId}",
            battle.BattleId, battle.TurnNum, battle.ActivePlayerId);
        PersistBattle(battle);
    }

    private void HandleRetry(PvpRetryCommandRequestClient retry, PvpSession session)
    {
        if (!TryGetPlayer(session, retry.BattleId, out PvpBattleState? battle, out PvpPlayerState? player) || retry.TurnNum != battle.TurnNum)
            return;

        PvpPlayerState sender = battle.Other(player.ProfileId);
        Log.Information("PvP retry: BattleId={BattleId}, Turn={Turn}, Requester={ProfileId}, LastCommand={LastCommand}",
            battle.BattleId, retry.TurnNum, player.ProfileId, retry.CommandNum);
        if (sender.PvpSession != null)
        {
            Send(sender.PvpSession, new PvpRetryCommandRequestServer
            {
                BattleId = battle.BattleId,
                TurnNum = retry.TurnNum,
                CommandNums = new List<short> { (short)(retry.CommandNum + 1), -1 }
            }, new PvpRetryCommandRequestServerBinarySerializer());
            return;
        }

        foreach (PvpActionEx command in sender.Commands.Where(command => command.CommandNum > retry.CommandNum).OrderBy(command => command.CommandNum))
            Send(session, command, new PvpActionExBinarySerializer());
        if (battle.EndTurn != null && battle.ActivePlayerId == sender.ProfileId && battle.EndTurn.CommandNum > retry.CommandNum)
            Send(session, battle.EndTurn, new PvpEndTurnBinarySerializer());
    }

    private void HandleDrop(PvpDropPlayer drop, PvpSession session)
    {
        if (!TryGetPlayer(session, drop.BattleId, out PvpBattleState? battle, out PvpPlayerState? player) || battle.Finished)
            return;

        Log.Information("PvP drop: BattleId={BattleId}, ProfileId={ProfileId}, Type={Type}", battle.BattleId, player.ProfileId, drop.Type);
        switch (drop.Type)
        {
            case PvpEndBattle.ResultSurrender:
                SendSystem(battle.Other(player.ProfileId), PvpSystemMessage.Surrendered, player.ProfileId);
                FinishBattleNoLock(battle, battle.Other(player.ProfileId).ProfileId, "surrender", false);
                break;
            case PvpEndBattle.ResultIamCheater:
                FinishBattleNoLock(battle, battle.Other(player.ProfileId).ProfileId, "client_loss", false);
                break;
            case PvpEndBattle.ResultStuck:
            case PvpEndBattle.ResultDesync:
            case PvpEndBattle.ResultOpponentCheater:
                FinishBattleNoLock(battle, null, "desync", true);
                break;
        }
    }

    private void HandleChat(PvpChatMessage chat, PvpSession session)
    {
        if (!TryGetPlayer(session, chat.BattleId, out PvpBattleState? battle, out PvpPlayerState? player))
            return;
        Send(battle.Other(player.ProfileId).PvpSession, chat, new PvpChatMessageBinarySerializer());
    }

    private void FinishBattleNoLock(PvpBattleState battle, uint? winnerId, string reason, bool desync)
    {
        if (battle.Finished)
            return;

        MainServerSession apiSession = battle.Players[0].MainSession;
        PvpFinishResponse result = (PvpFinishResponse)_finishController.ProcessMessage(new PvpFinishRequest
        {
            BattleId = battle.BattleId,
            WinnerId = winnerId,
            Reason = reason
        }, apiSession);

        battle.Finished = true;
        foreach (PvpPlayerState player in battle.Players)
        {
            player.ReconnectTimer?.Dispose();
            player.ReconnectTimer = null;
        }

        PvpEndBattle message = new()
        {
            BattleId = battle.BattleId,
            TurnNum = battle.TurnNum,
            CommandNum = battle.LastCommandNum,
            Desync = desync,
            Players = battle.Players.Select(player => player.ProfileId).ToList(),
            Results = battle.Players.Select(player => winnerId == null ? (byte)3 : player.ProfileId == winnerId ? (byte)0 : (byte)1).ToList(),
            Signatures = battle.Players.Select(_ => Array.Empty<byte>()).ToList()
        };
        foreach (PvpPlayerState player in battle.Players)
            Send(player.PvpSession, message, new PvpEndBattleBinarySerializer());

        PersistBattle(battle);
        Log.Information("PvP finished: BattleId={BattleId}, WinnerId={WinnerId}, Reason={Reason}, Desync={Desync}, Results={Results}",
            battle.BattleId, winnerId, reason, desync,
            result.Players.Select(player => $"{player.ProfileId}:outcome={player.Outcome},rating={player.RatingDelta},money={player.MoneyDelta}").ToArray());
    }

    private void HandleReconnectTimeout(uint battleId, uint profileId)
    {
        try
        {
            lock (_sync)
            {
                if (!_battles.TryGetValue(battleId, out PvpBattleState? battle) || battle.Finished)
                    return;
                PvpPlayerState player = battle.Players.First(item => item.ProfileId == profileId);
                if (player.PvpSession != null)
                    return;
                PvpPlayerState opponent = battle.Other(profileId);
                uint? winnerId = opponent.PvpSession == null ? null : opponent.ProfileId;
                Log.Information("PvP reconnect timeout: BattleId={BattleId}, ProfileId={ProfileId}, WinnerId={WinnerId}", battleId, profileId, winnerId);
                FinishBattleNoLock(battle, winnerId, "disconnect", false);
            }
        }
        catch (Exception exception)
        {
            Log.Error(exception, "PvP reconnect timeout failed: BattleId={BattleId}, ProfileId={ProfileId}", battleId, profileId);
        }
    }

    private void ScheduleTimeoutNoLock(PvpBattleState battle, PvpPlayerState player)
    {
        player.ReconnectTimer?.Dispose();
        int timeout = Math.Max(1, Config.PvpConfig.ReconnectTimeoutSeconds) * 1000;
        player.ReconnectTimer = new Timer(_ => HandleReconnectTimeout(battle.BattleId, player.ProfileId), null, timeout, Timeout.Infinite);
    }

    private bool TryGetPlayer(
        PvpSession session,
        uint battleId,
        [NotNullWhen(true)] out PvpBattleState? battle,
        [NotNullWhen(true)] out PvpPlayerState? player)
    {
        battle = null;
        player = null;
        if (session.ProfileId == 0 || session.BattleId != battleId || !_battles.TryGetValue(battleId, out battle) || battle.Finished)
            return false;
        player = battle.Players.FirstOrDefault(item => item.ProfileId == session.ProfileId);
        return player != null && ReferenceEquals(player.PvpSession, session);
    }

    private static WagerBattleRequestResult BuildWagerResult(PvpBattleState battle, PvpPlayerState target)
    {
        PvpPlayerState enemy = battle.Other(target.ProfileId);
        return new WagerBattleRequestResult
        {
            Host = battle.Host,
            Port = battle.Port,
            MapId = battle.MapId,
            FirstPlayerId = battle.FirstPlayerId,
            Seed = battle.Seed,
            BattleId = battle.BattleId,
            ReagentsForBattle = battle.Reagents,
            UserProfile = target.Profile,
            EnemyProfile = enemy.Profile
        };
    }

    private static void SendSystem(PvpPlayerState target, int type, uint profileId)
    {
        Send(target.PvpSession, new PvpSystemMessage { Type = type, ProfileId = profileId }, new PvpSystemMessageBinarySerializer());
    }

    private static void Send(PvpSession? target, ISerializable message, ICommandSerializer serializer)
    {
        if (target == null)
            return;
        try
        {
            target.SendMessage(message, serializer);
        }
        catch (Exception exception)
        {
            Log.Warning(exception, "PvP send failed: BattleId={BattleId}, ProfileId={ProfileId}, CommandId={CommandId}",
                target.BattleId, target.ProfileId, serializer.GetCommandId());
            target.CloseSession();
        }
    }

    private static WagerBattleRequestError Error(int code) => new() { Code = code };

    private void PersistQueue(PvpQueueEntry entry)
    {
        try
        {
            GetRedis()?.StringSet($"wormix:pvp:queue:{entry.ProfileId}", JsonConvert.SerializeObject(new
            {
                entry.ProfileId,
                entry.Request.Wager,
                entry.Request.MapId,
                entry.Request.Host,
                entry.Request.Port,
                EnqueuedAt = entry.EnqueuedAt
            }), TimeSpan.FromHours(2));
        }
        catch (Exception exception)
        {
            Log.Error(exception, "PvP Redis queue write failed: ProfileId={ProfileId}", entry.ProfileId);
        }
    }

    private void DeleteQueue(uint profileId)
    {
        try
        {
            GetRedis()?.KeyDelete($"wormix:pvp:queue:{profileId}");
        }
        catch (Exception exception)
        {
            Log.Error(exception, "PvP Redis queue delete failed: ProfileId={ProfileId}", profileId);
        }
    }

    private void PersistBattle(PvpBattleState battle)
    {
        try
        {
            GetRedis()?.StringSet($"wormix:pvp:battle:{battle.BattleId}", JsonConvert.SerializeObject(new
            {
                battle.BattleId,
                battle.Wager,
                battle.MapId,
                battle.Seed,
                battle.FirstPlayerId,
                battle.ActivePlayerId,
                battle.TurnNum,
                battle.LastCommandNum,
                battle.Finished,
                battle.Reagents,
                battle.EndTurn,
                battle.EndTurnResponse,
                Players = battle.Players.Select(player => new
                {
                    player.ProfileId,
                    player.PlayerNum,
                    Connected = player.PvpSession != null,
                    player.DisconnectedAt,
                    player.Commands
                }).ToArray()
            }), TimeSpan.FromHours(2));
        }
        catch (Exception exception)
        {
            Log.Error(exception, "PvP Redis battle write failed: BattleId={BattleId}", battle.BattleId);
        }
    }

    private void RemoveQueueNoLock(uint profileId)
    {
        if (_queue.Remove(profileId))
            DeleteQueue(profileId);
    }

    private IDatabase? GetRedis()
    {
        if (_redis != null)
            return _redis;
        if (Config.RedisConfig == null)
            return null;
        _redisConnection = ConnectionMultiplexer.Connect($"{Config.RedisConfig.Host}:{Config.RedisConfig.Port}");
        _redis = _redisConnection.GetDatabase();
        return _redis;
    }
}
