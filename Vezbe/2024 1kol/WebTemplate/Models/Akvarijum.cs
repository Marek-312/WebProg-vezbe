namespace WebTemplate.Models;

public class Akvarijum{

	[Key]
	public int id{get;set;}

	public required DateTime datumDodavanja{get;set;}

	public required int BrojJedinki { get; set; }

	public Rezervoar? rezervoar{get;set;}
	
	public Riba? riba{get;set;}

}