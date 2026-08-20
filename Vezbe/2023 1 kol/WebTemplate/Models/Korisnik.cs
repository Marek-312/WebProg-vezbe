namespace WebTemplate.Models;

public class Korisnik{
    [Key]
    public int id{get;set;}

    public required int sifraKorisnika{get;set;}

    public required string  ime{get;set;}

    public required string  prezIme{get;set;}

    public DateTime? datumRodjenja{get;set;}

    [StringLength(50, MinimumLength = 1, ErrorMessage = "Name must be between 2 and 50 characters")]
    public string? pol{get;set;}

    public int brojIznamljenihKnjiga{get;set;}=0;
}