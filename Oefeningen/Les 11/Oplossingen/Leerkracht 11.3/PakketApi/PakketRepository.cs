namespace PakketApi;

public class PakketRepository : IPakketRepository
{
    private readonly List<Pakket> _pakketten = new List<Pakket>
    {
        new Pakket { Id = 1, Status = "Onderweg" },
        new Pakket { Id = 2, Status = "Geleverd" }
    };

    public Task<Pakket?> ZoekOpIdAsync(int id)
    {
        // een lijst in het geheugen: er is niets om op te wachten
        return Task.FromResult(_pakketten.FirstOrDefault(p => p.Id == id));
    }
}
