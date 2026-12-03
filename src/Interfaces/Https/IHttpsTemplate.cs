using HttpServerLite;

namespace src.Interfaces.Https
{
    public interface IHttpsTemplate
    {
        Task CreateServer(string url, int port, bool ssl, HttpContext context);
    }
}