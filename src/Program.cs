using src.Infras.Https;

class Program
{
    public static async Task Main()
    {
        var routaDefoult = new RoutaDefoult();
        var serverRun = new ServerHttps();
        await serverRun.CreateServer("0.0.0.0", 8090, false,);
        Console.WriteLine("Aberto em http://127.0.0.1:8090");
    }
}