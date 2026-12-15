using System.Text;
using wormix_core.Server;

namespace wormix_core.Session;

public class DomainPolicySession(TcpServer server) : TcpSession(server)
{
    private const string PolicyRequest = "<policy-file-request/>\0";

    private const string _defaultPolicy =
        "<?xml version=\"1.0\"?>\n<cross-domain-policy>\n" +
        "<site-control permitted-cross-domain-policies=\"all\"/>\n" +
        "<allow-http-request-headers-from domain=\"*\" headers=\"*\" secure=\"false\"/>\n" +
        "<allow-access-from domain=\"*\" to-ports=\"*\" secure=\"false\"/>\n</cross-domain-policy>\0";

    protected override void OnMessage(Stream dataStream)
    {
        byte[] request = new byte[PolicyRequest.Length];
        int received = 0;
        while (received < request.Length)
        {
            int read = dataStream.Read(request, received, request.Length - received);
            if (read == 0)
                throw new EndOfStreamException("Incomplete policy request");

            received += read;
        }

        if (Encoding.UTF8.GetString(request) != PolicyRequest)
            throw new InvalidDataException("Invalid policy request");

        SendMessage(Encoding.UTF8.GetBytes(_defaultPolicy));
        CloseSession();
    }
}
