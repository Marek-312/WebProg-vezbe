namespace WebTemplate.Models;

public class Riba{
	
	[Key]
	public int id{get;set;}
	
	public required string nazivVrste{get;set;}
	
	public required double masa{get;set;}
	
	public required int godineStarosti{get;set;}


}