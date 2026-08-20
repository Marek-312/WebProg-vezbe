using System.ComponentModel.DataAnnotations;

namespace WebTemplate.Models;

public class Prodavnica
{
    [Key]
    public int Id { get; set; }

    public required string NazivProdavnice { get; set; }
}