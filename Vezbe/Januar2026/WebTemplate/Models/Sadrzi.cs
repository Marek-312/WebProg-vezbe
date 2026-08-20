using System.ComponentModel.DataAnnotations;

namespace WebTemplate.Models;

public enum Velicina { S, M, L }

public class Sadrzi
{
    [Key]
    public int Id { get; set; }

    public int OdecaId { get; set; }
    public required Odeca Odeca { get; set; }

    public int ProdavnicaId { get; set; }
    public required Prodavnica Prodavnica { get; set; }

    public required int BrojArtikla { get; set; }

    public required Velicina Velicina { get; set; }
}