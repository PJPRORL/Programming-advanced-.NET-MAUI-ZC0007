namespace WebApi.Services;

public interface IKlantkortingService
{
    Task<KortingResultaat> BerekenAsync(string klantnaam, decimal bedrag);
}
