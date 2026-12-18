using wormix_core.Server;

namespace wormix_core.Configuration;

public class ConfigParser
{
    private Dictionary<string, IServer?> _servers = new();
    
    public void Parse(string configData)
    {
        ServersSetupConfig? config = JsonConvert.DeserializeObject<ServersSetupConfig>(configData);
        if(config == null)
            return;

        if (config.ApiUrl == null || string.IsNullOrWhiteSpace(config.ApiUrl))
            throw new Exception("ApiUrl is undefined!");

        Config.Url = config.ApiUrl;


        if (config.Redis == null)
            throw new Exception("Can't find redis configuration");

        Config.RedisConfig = config.Redis;
        Config.PvpConfig = config.Pvp;
        
        string serverAddress = config.Local ? "127.0.0.1" : "0.0.0.0";
        foreach (var server in config.Servers)
        {
            if (!server.Value.Enabled)
                continue;
                
            _servers.TryAdd(server.Key, new Func<IServer?>(() =>
            {
                switch (server.Key)
                {
                    case "main":
                        return new MainServer(serverAddress, server.Value.Port)
                        {
                            MaxPacketSize = server.Value.MaxPacketSize
                        };
                    case "policy":
                        return new DomainPolicyServer(serverAddress, server.Value.Port)
                        {
                            MaxPacketSize = server.Value.MaxPacketSize
                        };
                    case "pvp":
                        return new PvpServer(serverAddress, server.Value.Port)
                        {
                            MaxPacketSize = server.Value.MaxPacketSize
                        };
                    case "achievements":
                        return new AchievementsServer(serverAddress, server.Value.Port)
                        {
                            MaxPacketSize = server.Value.MaxPacketSize
                        };
                }

                return null;
                
            }).Invoke());
        }
    }

    public Dictionary<string, IServer?> GetServers() => _servers;
    
}