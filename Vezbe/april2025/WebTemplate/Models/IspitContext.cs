namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Fabrika> Fabrike { get; set; }
    public required DbSet<Silos> Silosi { get; set; }
    public required DbSet<SilosUFabrici> SilosiUFabrikama { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {

    }
}
