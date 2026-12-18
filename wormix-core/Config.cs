using wormix_core.Configuration;

namespace wormix_core;

public static class Config
{
    public static string Url = "";
    
    public static RedisConfiguration? RedisConfig = null;

    public static PvpConfiguration PvpConfig = new();
}