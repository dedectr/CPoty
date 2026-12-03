using HttpServerLite;
using src.Interfaces.Https;

namespace src.Infras.Https
{
    public class ServerHttps : IHttpsTemplate
    {

        public Webserver CreateServer(string host, int port)
        {
            Webserver server = new Webserver(
                    host,
                    port,
                    false,
                    null,
                    null,
                    RouteDefault

                );    // função que responde qualquer acesso

            // O construtor recebe o endereço, a porta, a configuração SSL e outros parâmetros, incluindo o método responsável pelas requisições.

            server.Settings.Headers.Host = $"https://{host}:{port}";
            return server;
        }
        private static async Task RouteDefault(HttpContext ctx)
        {
            string response = "Olá! Servidor funcionando.";

            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "text/plain";
            ctx.Response.ContentLength = response.Length;

            await ctx.Response.SendAsync(response);
        }
    }
}