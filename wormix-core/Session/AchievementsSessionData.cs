namespace wormix_core.Session;

public class AchievementsSessionData(string sessionId, string profileId)
{
    public string SessionId { get; set; } = sessionId;
    public string ProfileId { get; } = profileId;
}
