using Microsoft.EntityFrameworkCore;
using WebApi.Models;

namespace WebApi.Data;

public class BoekCatalogusContext : DbContext
{
    public BoekCatalogusContext(DbContextOptions<BoekCatalogusContext> options)
        : base(options) { }

    public DbSet<Boek> Boeken { get; set; }
}
