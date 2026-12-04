using HttpServerLite;
using src.Interfaces.Https;
using src.Infra.Logs;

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
            string ipSalvar = ctx.Request.Source.IpAddress;
            int portSave = ctx.Request.Source.Port;


            string response = $"SLK!";
            ctx.Response.StatusCode = 200;
            ctx.Response.ContentType = "text/plain; charset=uft-8";
            ctx.Response.ContentLength = response.Length;
            await ctx.Response.SendAsync(response);

            string save = $" IP: {ipSalvar},Porta: {portSave} \n";
            await RegisterLogs.SaveLogs(save);
        }
    }
}