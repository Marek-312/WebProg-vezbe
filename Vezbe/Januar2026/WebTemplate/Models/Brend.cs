namespace WebTemplate.Models;

public class Brend
{
    [Key]
    public int Id { get; set; }

    public required string NazivBrenda { get; set; }
}