namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Korisnik> korisnici{get;set;}
    public required DbSet<Knjiga> knjige{get;set;}
    public required DbSet<Iznamljivanje> iznamljivanja{get;set;}

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
