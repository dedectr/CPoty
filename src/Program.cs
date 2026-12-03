using src.Infra.Logs;
using src.Infras.Https;
using src.Interfaces.Https;

class Program
{
    public static async Task Main()
    {
        var logsRUn = new RegisterLogs();
        var iTemplateHttps = new ServerHttps();
        var serverfabric = iTemplateHttps.CreateServer("0.0.0.0", 8090);
        serverfabric.Start();
        Console.WriteLine("Aberto em http://127.0.0.1:8090");
        Console.ReadKey();
        serverfabric.Stop();

    }
}