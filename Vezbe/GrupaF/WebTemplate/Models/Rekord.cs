namespace WebTemplate.Models;

public class Rekord
{
    [Key]
    public int ID { get; set; }
    public string? informacijaOTakmicenju { get; set; }
    public required DateTime DatumDesavanjaRekorda { get; set; }

    public int? RekorderID { get; set; }
    public Rekorder? rekorder { get; set; }

    public int? DisciplinaID { get; set; }
    public Disciplina? disciplina { get; set; }
}