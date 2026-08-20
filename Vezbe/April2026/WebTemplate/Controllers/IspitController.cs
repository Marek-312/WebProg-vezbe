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
    [HttpPost("NapraviStudenta")]
    public async Task<ActionResult> NapraviStudenta([FromBody]Student student){ 
        try{
            await Context.Studenti.AddAsync(student);
            await Context.SaveChangesAsync();

            return Ok(student);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpPost("NapraviIspit")]
    public async Task<ActionResult> NapraviStudenta([FromBody]Ispit student){ 
        try{
            await Context.Ispiti.AddAsync(student);
            await Context.SaveChangesAsync();

            return Ok(student);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpPost("NapraviRok")]
    public async Task<ActionResult> NapraviStudenta([FromBody]IspitniRok student){ 
        try{
            await Context.IspitniRokovi.AddAsync(student);
            await Context.SaveChangesAsync();

            return Ok(student);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpPost("PoloziIspit/{Ispitid}/{StudentId}/{Ocena}/{IspitniRok}")]
    public async Task<ActionResult> PoloziIspit(int Ispitid,int StudentId,int Ocena,int IspitniRok){ 
        try{
            var student=await Context.Studenti.Where(c=>c.Id==StudentId).FirstOrDefaultAsync();
            if(student==null){
                return NotFound("Nema tog studenta");
            }
            var ispit=await Context.Ispiti.Where(c=>c.Id==Ispitid).FirstOrDefaultAsync();
            if(ispit==null){
                return NotFound("Nema tog ispita");
            }
            var ispRok=await Context.IspitniRokovi.Where(c=>c.Id==IspitniRok).FirstOrDefaultAsync();
            if(ispit==null){
                return NotFound("Ne postoji taj ispitniRok");
            }
            PolozeniIspit polIspit=new PolozeniIspit{
                IspitId=Ispitid,
                Ispit=ispit,
                StudentId=StudentId,
                Student=student,
                Ocena=Ocena,
                IspitniRokId=IspitniRok,
                IspitniRok=ispRok
            };
            await Context.PolozenIspit.AddAsync(polIspit);
            await Context.SaveChangesAsync();
            return Ok(polIspit);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveIspite")]
    public async Task<ActionResult> VratiSveIspite(){
           try{
            var PolIspiti=await Context.Ispiti
            .ToListAsync();
            return Ok(PolIspiti);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSveRokove")]
    public async Task<ActionResult> VratiSveRokove(){
           try{
            var PolIspiti=await Context.IspitniRokovi
            .ToListAsync();
            return Ok(PolIspiti);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }
    [HttpGet("VratiSvePolozeneIspite/{rokId}/{ispitId}")]
    public async Task<ActionResult> VratiSvePolozeneIspite(int rokId,int ispitId){
        try{
            var PolIspiti=await Context.PolozenIspit
            .Include(c=>c.Student)
            .Include(c=>c.Ispit)
            .Include(c=>c.IspitniRok)
            .Where(c=>c.IspitniRok.Id==rokId&&c.Ispit.Id==ispitId)
            .ToListAsync();
            return Ok(PolIspiti);
        }
        catch(Exception e){

            return BadRequest(e.Message);
        }
    }

    
}
