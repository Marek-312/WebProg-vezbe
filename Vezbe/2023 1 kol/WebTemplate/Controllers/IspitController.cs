namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IspitController : ControllerBase
{
    public IspitContext Context { get; set; }

    public IspitController(IspitContext context)
    {
        Context = context;
    }
    
    [HttpPost("DodavanjeKnjige")]
    public async Task<ActionResult>DodavanjeKnjige([FromBody]Knjiga knjiga){

        try{
            await Context.knjige.AddAsync(knjiga);
            await Context.SaveChangesAsync();
            return Ok(knjiga);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("DodavanjeKorisnika")]
    public async Task<ActionResult>DodavanjeKorisnika([FromBody]Korisnik korisnik){

        try{
            await Context.korisnici.AddAsync(korisnik);
            await Context.SaveChangesAsync();
            return Ok(korisnik);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("IznamljivanjeKnjige/{sifraKnjige}/{sifraKorisnika}/{brojDana}")]
    public async Task<ActionResult>IznamljivanjeKnjige(int sifraKnjige,int sifraKorisnika,int brojDana){
        try{
            var knjigaZaIznamljivanje=await Context.knjige.FindAsync(sifraKnjige);
            
            if(knjigaZaIznamljivanje==null){
                
                return NotFound("Ta knjiga ne postoji");
            
            }
            
            if(knjigaZaIznamljivanje.brojPrimerakauBiblioteci<1){
            
                return Ok("Nema te knjige trenutno u magacinu");
            
            }
            var korisnikKojiIznamljuje=await Context.korisnici.
            Where(c=>c.sifraKorisnika==sifraKorisnika)
            .FirstOrDefaultAsync();
            
            if(korisnikKojiIznamljuje==null){

                return NotFound("Korisnk ne postoji");

            }

            if(korisnikKojiIznamljuje.brojIznamljenihKnjiga >= 5){
                
                return Ok("Korisnik ne sme iznajmiti vise od 5 knjiga");
            
            }

           var novoIznamljivanje=new Iznamljivanje{
                iznamljenaKnjiga=knjigaZaIznamljivanje,
                iznamljivac=korisnikKojiIznamljuje,
                datumIznamljivanja=DateTime.UtcNow,
                brojDanaZaVracanje=brojDana
            };
            korisnikKojiIznamljuje.brojIznamljenihKnjiga++;
            knjigaZaIznamljivanje.brojPrimerakauBiblioteci--;
            await Context.iznamljivanja.AddAsync(novoIznamljivanje);
            await Context.SaveChangesAsync();
            return Ok(novoIznamljivanje);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }

    }
    [HttpDelete("VracanjeKnjige/{sifraKnjige}/{sifraKorisnika}")]
    public async Task<ActionResult>VracanjeKnjige(int sifraKnjige,int sifraKorisnika){
     try{
            var knjigaZaIznamljivanje=await Context.knjige.FindAsync(sifraKnjige);
            
            if(knjigaZaIznamljivanje==null){
                
                return NotFound("Ta knjiga ne postoji");
            
            }
            
            if(knjigaZaIznamljivanje.brojPrimerakauBiblioteci<1){
            
                return Ok("Nema te knjige trenutno u magacinu");
            
            }
            var korisnikKojiIznamljuje=await Context.korisnici.
            Where(c=>c.sifraKorisnika==sifraKorisnika)
            .FirstOrDefaultAsync();
            
            if(korisnikKojiIznamljuje==null){

                return NotFound("Korisnk ne postoji");

            }

            if(korisnikKojiIznamljuje.brojIznamljenihKnjiga <1){
                
                return Ok("Korisnik nije iznamjio niti jednu knjigu");
            
            }
            var iznamljivanjeZaTraziti=await Context.iznamljivanja
            .Where(c=>c.iznamljenaKnjiga==knjigaZaIznamljivanje&&c.iznamljivac==korisnikKojiIznamljuje)
            .FirstOrDefaultAsync();
            if(iznamljivanjeZaTraziti==null){
                return NotFound("Taj korisnik nije iznajmio tu knjigu");
            }
            Context.iznamljivanja.Remove(iznamljivanjeZaTraziti);
            await Context.SaveChangesAsync();
            return Ok(iznamljivanjeZaTraziti);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }

    }
    [HttpPost("NeVracenjeKnjige")]
    public async Task<ActionResult>NeVracenjeKnjige(){
        try{
        var sveKnjigeKojeNisuVracenePosleOdredjenogBrojaDana=await Context.iznamljivanja
        .Where(c=>EF.Functions.DateDiffDay(c.datumIznamljivanja,DateTime.UtcNow)>c.brojDanaZaVracanje)
        .ToListAsync();
        return Ok(sveKnjigeKojeNisuVracenePosleOdredjenogBrojaDana);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
}
