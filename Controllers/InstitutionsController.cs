using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class InstitutionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public InstitutionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Institution
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Institution>>> GetInstitution()
    {
        return await _context.Institutions.ToListAsync();
    }

    // GET: api/Institution/5
    [HttpGet("{institutionid}")]
    public async Task<ActionResult<Institution>> GetInstitution(int institutionid)
    {
        var institution = await _context.Institutions.FindAsync(institutionid);

        if (institution == null)
        {
            return NotFound();
        }

        return institution;
    }

    // PUT: api/Institution/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{institutionid}")]
    public async Task<IActionResult> PutInstitution(int? institutionid, Institution institution)
    {
        if (institutionid != institution.InstitutionId)
        {
            return BadRequest();
        }

        _context.Entry(institution).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!InstitutionExists(institutionid))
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

    // POST: api/Institution
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Institution>> PostInstitution(Institution institution)
    {
        _context.Institutions.Add(institution);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetInstitution", new { institutionid = institution.InstitutionId }, institution);
    }

    // DELETE: api/Institution/5
    [HttpDelete("{institutionid}")]
    public async Task<IActionResult> DeleteInstitution(int? institutionid)
    {
        var institution = await _context.Institutions.FindAsync(institutionid);
        if (institution == null)
        {
            return NotFound();
        }

        _context.Institutions.Remove(institution);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool InstitutionExists(int? institutionid)
    {
        return _context.Institutions.Any(e => e.InstitutionId == institutionid);
    }
}
