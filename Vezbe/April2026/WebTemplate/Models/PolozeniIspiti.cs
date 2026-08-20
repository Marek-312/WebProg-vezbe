namespace WebTemplate.Models;

public  class PolozeniIspit{
    [Key]
    public  int Id{get;set;}

    public required int IspitId{get;set;}
    public Ispit? Ispit{get;set;}

    public required int StudentId{get;set;}
    public Student? Student{get;set;}

    public required int Ocena{get;set;}

    public required int  IspitniRokId{get;set;}
    public IspitniRok? IspitniRok{get;set;}


}