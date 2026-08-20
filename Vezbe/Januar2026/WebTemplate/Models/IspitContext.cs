namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public required DbSet<Brend> brendovi{get;set;}

    public required DbSet<Odeca> odece{get;set;}
    
    public required DbSet<Prodavnica> prodavnice{get;set;}
    
    public required DbSet<Sadrzi> sadrzanja{get;set;}
    
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
