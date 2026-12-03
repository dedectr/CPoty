using HttpServerLite;
using src.Interfaces.Https;

namespace src.Infras.Https
{
    public class RoutaDefoult : IRotas
    {
        public async Task RouteAsyncLogic()
        {
            HttpContext ctx = new HttpContext();
            string texto = "Olá! Você acessou " + ctx.Request.Url.WithoutQuery;

            ctx.Response.StatusCode = 200;                    // 200 = OK
            ctx.Response.ContentType = "text/plain; charset=utf-8";
            await ctx.Response.SendAsync(texto);
        }
    }
}