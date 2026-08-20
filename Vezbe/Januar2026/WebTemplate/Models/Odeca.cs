using System.ComponentModel.DataAnnotations;

namespace WebTemplate.Models;

public class Odeca
{
    [Key]
    public int Id { get; set; }

    public required string SifraModela { get; set; }

    public required string Slika { get; set; }

    public required double Cena { get; set; }

    public int BrendId { get; set; }
    public required Brend Brend { get; set; }
}