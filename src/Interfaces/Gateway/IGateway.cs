namespace src.Interfaces.Gateway
{
    public interface IGateway
    {
        Task ExecuteAsync();
        Task TratamentoJson(string sla);
    }
}