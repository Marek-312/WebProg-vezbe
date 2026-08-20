namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Rezervoar>rezervoari{get;set;}

    public required DbSet<Riba>ribe{get;set;}
    
    public required DbSet<Akvarijum>akvarijumi{get;set;}
    
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
