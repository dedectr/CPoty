using HttpServerLite;

namespace src.Interfaces.Https
{
    public interface IHttpsTemplate
    {
        Webserver CreateServer(string host, int port);
    }
}