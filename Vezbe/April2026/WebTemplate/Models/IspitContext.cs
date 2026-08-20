namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Ispit> Ispiti{get;set;}
    public required DbSet<Student> Studenti{get;set;}
    public required DbSet<PolozeniIspit> PolozenIspit{get;set;}
    public required DbSet<IspitniRok> IspitniRokovi{get;set;}
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
