namespace WebTemplate.Models;

public class Silos
{
    [Key]
    public int Id { get; set; }

    public required string Naziv { get; set; }

    public required double kapacitet { get; set; }

}