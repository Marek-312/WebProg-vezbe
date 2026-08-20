namespace WebTemplate.Models;

public class GrupaFContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Rekord> rekordi{get;set;}
    public required DbSet<Disciplina> discipline{get;set;}
    public required DbSet<Rekorder> rekorderi{get;set;}
    
    public GrupaFContext(DbContextOptions options) : base(options)
    {
        
    }
}
