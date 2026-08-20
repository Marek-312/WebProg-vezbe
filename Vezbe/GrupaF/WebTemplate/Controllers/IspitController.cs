namespace WebTemplate.Controllers;

[ApiController]
[Route("[controller]")]
public class IspitController : ControllerBase
{
    public GrupaFContext Context { get; set; }

    public IspitController(GrupaFContext context)
    {
        Context = context;
    }
    [HttpPost("DodajRekordera")]
    async public Task<ActionResult>DodajRekordera([FromBody]Rekorder rekorder){
        try{
        await Context.rekorderi.AddAsync(rekorder);
        await Context.SaveChangesAsync();
        return Ok(rekorder);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("DodajDisciplinu")]
    async public Task<ActionResult>DodajDisciplinu([FromBody]Disciplina disciplina){
        try{
        await Context.discipline.AddAsync(disciplina);
        await Context.SaveChangesAsync();
        return Ok(disciplina);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
    [HttpPost("Dodajrekord")]
    async public Task<ActionResult>DodajRekord([FromBody]Rekord rekord){
        try{
            await Context.rekordi.AddAsync(rekord);
            await Context.SaveChangesAsync();
            return Ok(rekord);
        }
        catch(Exception e){
            return BadRequest(e.Message);
        }
    }
   [HttpDelete("ObrisiRekordera/{id}")]
    async public Task<ActionResult> ObrisiRekordera(int id)
    {
        try
        {
            var rekorder = await Context.rekorderi
                .Include(r => r.rekordi)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (rekorder == null)
            {
                return NotFound($"Rekorder sa ID {id} ne postoji.");
            }

            Context.rekorderi.Remove(rekorder);
            await Context.SaveChangesAsync();

            return Ok($"Rekorder sa ID {id} je uspesno obrisan.");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("PronalazenjeRekorderaOdDatuma/{datum}")]
    public async Task<ActionResult>PronalazenjeRekorderaOdDatuma(DateTime datum){
         try{
            var rekorderi = await Context.rekorderi
            .Where(c => c.rekordi != null && c.rekordi.Any(r => r.DatumDesavanjaRekorda >= datum))
            .Include(r => r.rekordi)
            .ToListAsync();
        
            if(rekorderi.Any()){
            return Ok(rekorderi);
            }
            else{
                return BadRequest("Ne postoji taakav rekorder");
            }

        }
        catch(Exception e){
            return BadRequest(e.Message);
        }

    }
    [HttpGet("PronalazenjeNajstarijeDiscipline")]
    public async Task<ActionResult> PronalazenjeNajstarijeDiscipline()
    {
        try
        {
           var najstarijaDisciplina = await Context.discipline
            .Where(c => Context.rekordi.Count(r => r.DisciplinaID == c.ID) < 10)
            .OrderBy(c => c.DatumOdrzavanja)
            .FirstOrDefaultAsync();

            if (najstarijaDisciplina != null)
            {
                return Ok(najstarijaDisciplina);
            }
            else
            {
                return NotFound("Ne postoji takva disciplina.");
            }
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}
