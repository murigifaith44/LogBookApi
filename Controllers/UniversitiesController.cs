using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class UniversitiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public UniversitiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/University
    [HttpGet]
    public async Task<ActionResult<IEnumerable<University>>> GetUniversity()
    {
        return await _context.University.ToListAsync();
    }

    // GET: api/University/5
    [HttpGet("{universityid}")]
    public async Task<ActionResult<University>> GetUniversity(int universityid)
    {
        var university = await _context.University.FindAsync(universityid);

        if (university == null)
        {
            return NotFound();
        }

        return university;
    }

    // PUT: api/University/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{universityid}")]
    public async Task<IActionResult> PutUniversity(int? universityid, University university)
    {
        if (universityid != university.UniversityId)
        {
            return BadRequest();
        }

        _context.Entry(university).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UniversityExists(universityid))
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

    // POST: api/University
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<University>> PostUniversity(University university)
    {
        _context.University.Add(university);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetUniversity", new { universityid = university.UniversityId }, university);
    }

    // DELETE: api/University/5
    [HttpDelete("{universityid}")]
    public async Task<IActionResult> DeleteUniversity(int? universityid)
    {
        var university = await _context.University.FindAsync(universityid);
        if (university == null)
        {
            return NotFound();
        }

        _context.University.Remove(university);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool UniversityExists(int? universityid)
    {
        return _context.University.Any(e => e.UniversityId == universityid);
    }
}
