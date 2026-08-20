namespace WebTemplate.Models;

public class Iznamljivanje{
    [Key]
    public int id{get;set;}

    public Knjiga? iznamljenaKnjiga{get;set;}

    public Korisnik? iznamljivac{get;set;}

    public required DateTime datumIznamljivanja{get;set;}

    public required int brojDanaZaVracanje{get;set;}
}