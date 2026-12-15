using System.Net;

namespace wormix_core.Server;

public interface IServer
{
    EndPoint EndPoint { get; }
    void Start();
    void Stop();
}
