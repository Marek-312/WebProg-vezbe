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
            .Select(c => c.Silosi)
            .ToListAsync();
            return Ok(fab);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

}
