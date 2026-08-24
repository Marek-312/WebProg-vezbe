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
    [HttpPost("NapraviFabriku")]
    public async Task<ActionResult> NapraviFabriku([FromBody] Fabrika fabrika)
    {
        try
        {
            await Context.Fabrike.AddAsync(fabrika);
            await Context.SaveChangesAsync();
            return Ok(fabrika);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("NapraviSilos")]
    public async Task<ActionResult> NapraviSilos([FromBody] Silos fabrika)
    {
        try
        {
            await Context.Silosi.AddAsync(fabrika);
            await Context.SaveChangesAsync();
            return Ok(fabrika);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("DodajSilosUFabriku/{FabrikaID}/{SilosId}/{Popunjenost}")]
    public async Task<ActionResult> DodajSilosUFabriku(int FabrikaID, int SilosId, int Popunjenost)
    {
        try
        {
            var sil = new SilosUFabrici
            {
                FabrikaId = FabrikaID,
                SilosId = SilosId,
                PopunjenostUTonama = Popunjenost,

            };
            await Context.SilosiUFabrikama.AddAsync(sil);
            await Context.SaveChangesAsync();
            return Ok(sil);

        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveFabrike")]
    public async Task<ActionResult> VratiSveFabrike()
    {
        try
        {
            var fab = await Context.Fabrike.ToListAsync();
            return Ok(fab);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("VratiSveSiloseUFabrici/{fabrikaId}")]
    public async Task<ActionResult> VratiSveSiloseUFabrici(int fabrikaId)
    {
        try
        {
            var fab = await Context.SilosiUFabrikama
            .Where(c => c.FabrikaId == fabrikaId)
            .Include(c => c.Silosi)
            .Select(c => new { c.Silosi, c.PopunjenostUTonama })
            .ToListAsync();
            return Ok(fab);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("SipiUSilos/{kolicina}/{silosId}/{fabrikaId}")]
    public async Task<ActionResult> SipiUSilos(int kolicina, int silosId, int fabrikaId)
    {
        try
        {
            var trazeniSilos = await Context.SilosiUFabrikama
                .Include(c => c.Silosi)
                .Where(c => c.SilosId == silosId)
                .Where(c => c.FabrikaId == fabrikaId)
                .FirstOrDefaultAsync();

            if (trazeniSilos == null)
            {
                return NotFound();
            }

            double dodatiProcenat = (double)kolicina / trazeniSilos.Silosi.kapacitet * 100;
            double noviProcenat = trazeniSilos.PopunjenostUTonama + dodatiProcenat;

            if ((int)Math.Round(noviProcenat) > 100)
            {
                return BadRequest("Silos nema dovoljno kapaciteta za tu kolicinu.");
            }

            trazeniSilos.PopunjenostUTonama = (int)Math.Round(noviProcenat);

            await Context.SaveChangesAsync();

            return Ok(trazeniSilos);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

}
