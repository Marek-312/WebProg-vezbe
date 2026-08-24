namespace WebTemplate.Models;

public class SilosUFabrici
{
    [Key]
    public int Id { get; set; }

    public required int FabrikaId { get; set; }
    public Fabrika? Fabrike { get; set; }

    public required int SilosId { get; set; }
    public Silos? Silosi { get; set; }

    public required int PopunjenostUTonama { get; set; }


}