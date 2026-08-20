namespace WebTemplate.Models;

public class Student{
    [Key]
    public int Id{get;set;}

    public required int Indeks{get;set;}
    public required string Ime{get;set;}
    public required string Prezime{get;set;}
  
}