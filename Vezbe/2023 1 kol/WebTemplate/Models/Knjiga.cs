namespace WebTemplate.Models;

public class Knjiga{
    [Key]
    public int id{get;set;}

    public required string naslov{get;set;}

   
    public required DateTime datumIzdavanja{get;set;}

    public required string autor{get;set;}

    public required string zanr{get;set;}

    public required int brojPrimerakauBiblioteci {get;set;}=0;

    public int brojIznamljenihPrimeraka{get;set;}=0;

}