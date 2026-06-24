using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class AssessorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public AssessorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Assessor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Assessor>>> GetAssessor()
    {
        ResponseModel<Assessor>
            response=new ResponseModel<Assessor>();
        var allassessors= await _context.Assessor.ToListAsync();

        return allassessors;
    }

    // GET: api/Assessor/5
    [HttpGet("{assessorid}")]
    public async Task<ActionResult<Assessor>> GetAssessor(int assessorid)
    {
        try
        {
            ResponseModel<Assessor> response = new();
            var assessor = await _context.Assessor.FindAsync(assessorid);

            if (assessor == null)
            {
                response.IsSuccess = false;
                response.Message = "Assessor not found";
                response.Exception = "Error ocurred";
                response.Data = null;
                return NotFound(response);
            }
            response.IsSuccess=true;
            response.Message = "Assessor Found";
            response.Data = assessor;

            return Ok(response);
        }
        catch (Exception ex)
        {
            ResponseModel<Assessor> response = new();
            response.IsSuccess = false;
            response.Message = ex.Message;
            response.Data = null;
            return StatusCode(500, response);
        }
    }

    // PUT: api/Assessor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{assessorid}")]
    public async Task<IActionResult> PutAssessor(int? assessorid, Assessor assessor)
    {
        if (assessorid != assessor.AssessorId)
        {
            return BadRequest();
        }

        _context.Entry(assessor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AssessorExists(assessorid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Assessor
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Assessor>> PostAssessor(Assessor assessor)
    {
        _context.Assessor.Add(assessor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetAssessor", new { assessorid = assessor.AssessorId }, assessor);
    }

    // DELETE: api/Assessor/5
    [HttpDelete("{assessorid}")]
    public async Task<IActionResult> DeleteAssessor(int? assessorid)
    {
        var assessor = await _context.Assessor.FindAsync(assessorid);
        if (assessor == null)
        {
            return NotFound();
        }

        _context.Assessor.Remove(assessor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AssessorExists(int? assessorid)
    {
        return _context.Assessor.Any(e => e.AssessorId == assessorid);
    }
}
