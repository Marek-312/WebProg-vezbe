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
    [HttpPost("NapraviBrend")]
    public async Task<ActionResult>NapraviBrend([FromBody]Brend brend){
        try{
            await Context.brendovi.AddAsync(brend);
            await Context.SaveChangesAsync();
            return Ok(brend);
        }
        catch(Exception e){
            return BadRequest(e);
        }
    }
    [HttpPost("NapraviOdecu")]
    public async Task<ActionResult>NapraviOdecu([FromBody]Odeca odeca){
        try{
            await Context.odece.AddAsync(odeca);
            await Context.SaveChangesAsync();
            return Ok(odeca);
        }
        catch(Exception e){
            return BadRequest(e);
        }
    }
    [HttpPost("NapraviProdavnicu")]
    public async Task<ActionResult>NapraviOdecu([FromBody]Prodavnica prodavnica){
        try{
            await Context.prodavnice.AddAsync(prodavnica);
            await Context.SaveChangesAsync();
            return Ok(prodavnica);
        }
        catch(Exception e){
            return BadRequest(e);
        }
    }
    [HttpPost("DodajArtikleUProdavnicu/{IdOdece}/{IdProdavnice}/{BrojArtikla}/{Velicina}")]
    public async Task<ActionResult>DodajArtikleUProdavnicu(int IdOdece,int IdProdavnice,int BrojArtikla,string Velicina){
        try{
            if (!Enum.TryParse<Velicina>(Velicina, true, out var parsedVelicina))
                return BadRequest($"Nevalidna velicina: {Velicina}");

            var odeca = await Context.odece.FindAsync(IdOdece);
            if (odeca == null)
            {
                return NotFound("Ne postoji ta odeca");
            }

            var prodavnica = await Context.prodavnice.FindAsync(IdProdavnice);
            if (prodavnica == null)
            {
                return NotFound("Ne postoji ta prodavnica");
            }

            Sadrzi novoSadrzanje = new Sadrzi
            {
                OdecaId = IdOdece,
                Odeca = odeca,
                ProdavnicaId = IdProdavnice,
                Prodavnica = prodavnica,
                BrojArtikla = BrojArtikla,
                Velicina = parsedVelicina
            };

            await Context.sadrzanja.AddAsync(novoSadrzanje);
            await Context.SaveChangesAsync();
            return Ok(novoSadrzanje);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPatch("Kupi/{idArtikla}/{idProdavnice}/{velicina}")]
    public async Task<ActionResult> Kupi(int idArtikla, int idProdavnice, string velicina)
    {
        try
        {
            if (!Enum.TryParse<Velicina>(velicina, true, out var parsedVelicina))
                return BadRequest($"Nevalidna velicina: {velicina}");

            var kupljeniArtikl = await Context.sadrzanja
                .Where(c => c.OdecaId == idArtikla && c.ProdavnicaId == idProdavnice && c.Velicina == parsedVelicina)
                .FirstOrDefaultAsync();

            if (kupljeniArtikl == null)
                return NotFound("Ovaj artikal ne postoji u toj prodavnici/velicini");

            if (kupljeniArtikl.BrojArtikla <= 0)
                return BadRequest("Nema vise tog artikla na stanju");

            kupljeniArtikl.BrojArtikla--;

            if (kupljeniArtikl.BrojArtikla == 0)
                Context.sadrzanja.Remove(kupljeniArtikl);

            await Context.SaveChangesAsync();
            return Ok("Uspesna kupovina");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveProdavnice")]
    public async Task<ActionResult> VratiSveProdavnice()
    {
        try{
            var prodavnice=await Context.prodavnice.ToListAsync();
        
            return Ok(prodavnice);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveBrendove/{prodId}")]
    public async Task<ActionResult> VratiSveBrendove(int prodId){
        try{
            var svaSadrzanja=await Context.sadrzanja
            .Include(c=>c.Odeca)
            .ThenInclude(c=>c.Brend)
            .Where(c=>c.ProdavnicaId==prodId)
            .Select(c=>c.Odeca.Brend)
            .ToListAsync();
            return Ok(svaSadrzanja);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSvuOdecu")]
    public async Task<ActionResult> VratiSvuOdecu()
    {
        try{
            var prodavnice=await Context.odece
            .Include(c=>c.Brend)
            .ToListAsync();
        
            return Ok(prodavnice);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSvaSadrzanja")]
    public async Task<ActionResult> VratiSvuSadrzanja()
    {
        try{
            var prodavnice=await Context.sadrzanja
            .ToListAsync();
        
            return Ok(prodavnice);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveArtikleIzProdavnice/{prodavnicaId}/{brendId}")]
    public async Task<ActionResult> VratiSveArtikleIzProdavnice(
        int prodavnicaId,
        int brendId,
        [FromQuery] string? velicina = null,
        [FromQuery] double cenaOd = 0,
        [FromQuery] double cenaDo = double.MaxValue)
    {
        try
        {
            Velicina? parsedVelicina = null;
            if (!string.IsNullOrEmpty(velicina))
            {
                if (!Enum.TryParse<Velicina>(velicina, true, out var v))
                    return BadRequest($"Nevalidna velicina: {velicina}");
                parsedVelicina = v;
            }

            var upit = Context.sadrzanja
                .Include(c => c.Odeca).ThenInclude(o => o.Brend)
                .Where(c => c.ProdavnicaId == prodavnicaId
                        && c.Odeca.BrendId == brendId
                        && c.BrojArtikla > 0
                        && c.Odeca.Cena >= cenaOd
                        && c.Odeca.Cena <= cenaDo);

            if (parsedVelicina.HasValue)
                upit = upit.Where(c => c.Velicina == parsedVelicina.Value);

            return Ok(await upit.ToListAsync());
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
