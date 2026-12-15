using wormix_core.Server;

namespace wormix_core.Configuration;

public class ServerConfig
{
    public int Port;
    public bool Enabled;
    public uint MaxPacketSize = TcpServer.DefaultMaxPacketSize;
}