using System.Net;
using System.Text;
using wormix_core.Extensions;
using wormix_core.Pragmatix.Wormix.Messages.Interfaces;
using wormix_core.Session;
using wormix_core.Server;

namespace wormix_core.Facades;

public class HttpProcessor
{
    public static JToken PostRequest(
        string url, 
        ISerializable request,
        IGameSession? session
        )
    {
        using (HttpClient client = new HttpClient())
        {
            if (session is AchievementsSession)
            {
                if (!string.IsNullOrWhiteSpace(session.GetToken()))
                    client.DefaultRequestHeaders.Add(AchievementsServer.SessionIdHeader, session.GetToken());
            }
            else
            {
                client.DefaultRequestHeaders.Add("X-TCP-SESSION", session?.GetSessionId().ToString());
                if (!string.IsNullOrWhiteSpace(session?.GetToken()))
                    client.DefaultRequestHeaders.Add("X-SESSION-KEY", session?.GetToken());
            }

            string jsonRequest = JsonConvert.SerializeObject(request);
            ColorPrint.WriteLine(jsonRequest, ConsoleColor.Blue);

            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            var response = client.PostAsync(url, content).Result;
            if (response.StatusCode != HttpStatusCode.OK)
                throw new Exception($"Http Request Error [{response.StatusCode}]");

            string result = response.Content.ReadAsStringAsync().Result;
            
            ColorPrint.WriteLine(result, ConsoleColor.Red);
            return JToken.Parse(result);
        }
    }
}