using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class SupervisorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public SupervisorsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Supervisor
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Supervisor>>> GetSupervisor()
    {
        return await _context.Supervisor.ToListAsync();
    }

    // GET: api/Supervisor/5
    [HttpGet("{supervisorid}")]
    public async Task<ActionResult<Supervisor>> GetSupervisor(int supervisorid)
    {
        var supervisor = await _context.Supervisor.FindAsync(supervisorid);

        if (supervisor == null)
        {
            return NotFound();
        }

        return supervisor;
    }

    // PUT: api/Supervisor/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{supervisorid}")]
    public async Task<IActionResult> PutSupervisor(int? supervisorid, Supervisor supervisor)
    {
        if (supervisorid != supervisor.SupervisorId)
        {
            return BadRequest();
        }

        _context.Entry(supervisor).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SupervisorExists(supervisorid))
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

    // POST: api/Supervisor
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Supervisor>> PostSupervisor(Supervisor supervisor)
    {
        _context.Supervisor.Add(supervisor);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSupervisor", new { supervisorid = supervisor.SupervisorId }, supervisor);
    }

    // DELETE: api/Supervisor/5
    [HttpDelete("{supervisorid}")]
    public async Task<IActionResult> DeleteSupervisor(int? supervisorid)
    {
        var supervisor = await _context.Supervisor.FindAsync(supervisorid);
        if (supervisor == null)
        {
            return NotFound();
        }

        _context.Supervisor.Remove(supervisor);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SupervisorExists(int? supervisorid)
    {
        return _context.Supervisor.Any(e => e.SupervisorId == supervisorid);
    }
}
