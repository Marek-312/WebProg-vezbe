namespace WebTemplate.Models;

public class Rezervoar{
	
	[Key]
	public int id{get;set;}
	
	[StringLength(6, MinimumLength = 6, ErrorMessage = "sifra mora da ima 6 karaktera")]
	public required string sifra{get;set;}

	public required double zapremina{get;set;}
	
	public required double temperatura{get;set;}

	public required DateTime DatumPosledjegCiscenja{get;set;}
	
	public required int? frekvencijaCiscenja{get;set;}
	
	public required int kapacitet{get;set;}

	public int brojTrenutnihRiba{get;set;}=0;
	
}