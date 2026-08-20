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
    [HttpPost("DodavanjeRezervoara")]
    public async Task<ActionResult>DodavanjeRezervoara([FromBody]Rezervoar rezervoar)
    {
        try
        {
            await Context.rezervoari.AddAsync(rezervoar);
            await Context.SaveChangesAsync();
            return Ok(rezervoar);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("DodavanjeRibe")]
    public async Task<ActionResult>DodavanjeRezervoara([FromBody]Riba riba)
    {
        try
        {
            await Context.ribe.AddAsync(riba);
            await Context.SaveChangesAsync();
            return Ok(riba);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("DodajRibuURezervoar /{idRibe}/{sifraRezervoara}")]
    public async Task<ActionResult>DodajRibuURezervoar(int idRibe,string sifraRezervoara)
    {
        try
        {
            
            var rezervoarKojSeTrazi=await Context.rezervoari
            .Where(c=>c.sifra==sifraRezervoara)
            .FirstOrDefaultAsync();
            
            if(rezervoarKojSeTrazi==null){
                
                return Ok("Ne postoji takav rezervoar");
            
            }
            
            var ribaKojaSeTrazi=await Context.ribe.FindAsync(idRibe);
            
            if(ribaKojaSeTrazi==null){
                
                return Ok("Ne postoji takva riba(ili nije pronadjena heheh)");
            
            }
            
            var akvarijumiSaZahtevom=await Context.akvarijumi.
            Where(h=>h.rezervoar==rezervoarKojSeTrazi)
            .ToListAsync();

            if(!akvarijumiSaZahtevom.Any()){
                var noviAkvarijum1=new Akvarijum{
                    datumDodavanja=DateTime.UtcNow,
                    BrojJedinki=1,
                    rezervoar=rezervoarKojSeTrazi,
                    riba=ribaKojaSeTrazi
                };
                await Context.akvarijumi.AddAsync(noviAkvarijum1);
                await Context.SaveChangesAsync();
                return Ok(noviAkvarijum1);
            }

            bool moze=false;
            foreach(var akv in akvarijumiSaZahtevom){
                var potrebnaRiba=akv.riba;

                if(ribaKojaSeTrazi!.masa*10<potrebnaRiba!.masa){
                    moze=true;
                }
            
            }

            if(!moze){

                return Ok("Riba ce biti pojedena i ne sme biti u akvarijumu, ili je akvarijum pun");
            
            }

            var noviAkvarijum=new Akvarijum{
                datumDodavanja=DateTime.UtcNow,
                BrojJedinki=1,
                rezervoar=rezervoarKojSeTrazi,
                riba=ribaKojaSeTrazi
            };
            await Context.akvarijumi.AddAsync(noviAkvarijum);
            ++rezervoarKojSeTrazi.kapacitet;

            await Context.SaveChangesAsync();
            return Ok("Dodata riba");
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPatch("AzurirajJednike/{sifraRibe}/{sifraRezervoara}/{noviDatum}")]
    public async Task<ActionResult> OcistiRezervoar(int sifraRibe,string sifraRezervoara,DateTime noviDatum)
    {
        try
        {
            var ribazaPromeniti=await Context.ribe.FirstOrDefaultAsync(c=>c.id==sifraRibe);
            
            if (ribazaPromeniti == null)
            {
                return NotFound("Riba ne postoji.");
            }

            var sifraRezervoaraZaPromeniti=await Context.rezervoari.FirstOrDefaultAsync(c=>c.sifra==sifraRezervoara);
            
            if (sifraRezervoaraZaPromeniti == null)
            {
                return NotFound("Rezervoar ne postoji.");
            }

            var akvarijumm = await Context.akvarijumi
            .Where(c=>c.riba==ribazaPromeniti&&c.rezervoar==sifraRezervoaraZaPromeniti)
            .FirstOrDefaultAsync();

            if (akvarijumm == null)
            {
                return NotFound("Akvarijum ne postoji.");
            }


            akvarijumm.datumDodavanja=noviDatum;

            await Context.SaveChangesAsync();

            return Ok(akvarijumm);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("RezervoariZaOcistiti")]
    public async Task<ActionResult>RezervoarZaOcistiti(){
        try{
            var rezervoariZaOcistiti=await Context.rezervoari
            .Where(r => EF.Functions.DateDiffDay(r.DatumPosledjegCiscenja, DateTime.UtcNow) >= r.frekvencijaCiscenja)
            .ToListAsync();
            return Ok(rezervoariZaOcistiti);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }

}
