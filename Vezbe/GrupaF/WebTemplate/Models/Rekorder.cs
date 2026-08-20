namespace WebTemplate.Models;

public class Rekorder
{
    [Key]
    public int ID { get; set; }   // not required — DB will assign this
    public required string ime { get; set; }
    public required string prezIme { get; set; }
    public required DateTime DatumRodjenja { get; set; }
    public required string pol { get; set; }
    public required string sport { get; set; }

    public List<Rekord>? rekordi { get; set; }
}