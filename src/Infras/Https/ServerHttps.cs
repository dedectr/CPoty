using HttpServerLite;
using src.Interfaces.Https;

namespace src.Infras.Https
{
    public class ServerHttps : IHttpsTemplate
    {
        public async Task CreateServer(string url, int port, bool ssl, HttpContext context)
        {
            Webserver server = new Webserver(hostname: url, port: port, ssl: ssl, pfxCertFilename: "a", pfxCertPassword: "asdad1", defaultRoute: context);
            server.Start();
        }
    }
}