namespace WebTemplate.Models;

public class Disciplina
{
    [Key]
    public  int ID{get;set;}
    public required string Naziv{get;set;}
    public required DateTime DatumOdrzavanja{get;set;}
    public required int BrojTakmicara{get;set;}
    public string? opis{get;set;}
    public List<Rekord>? rekordi{get;set;}
}
