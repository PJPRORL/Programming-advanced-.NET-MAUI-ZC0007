namespace WebApi.Services;

public interface IPlaatsService
{
    Task<PlaatsResultaat> BeoordeelAsync(int concertId, int zaalcapaciteit, int aantalGevraagd);
}
