using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class DailyPlansController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public DailyPlansController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/DailyPlan
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DailyPlan>>> GetDailyPlan()
    {
        return await _context.DailyPlan.ToListAsync();
    }

    // GET: api/DailyPlan/5
    [HttpGet("{dailyplanid}")]
    public async Task<ActionResult<DailyPlan>> GetDailyPlan(int dailyplanid)
    {
        var dailyplan = await _context.DailyPlan.FindAsync(dailyplanid);

        if (dailyplan == null)
        {
            return NotFound();
        }

        return dailyplan;
    }

    // PUT: api/DailyPlan/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{dailyplanid}")]
    public async Task<IActionResult> PutDailyPlan(int? dailyplanid, DailyPlan dailyplan)
    {
        if (dailyplanid != dailyplan.DailyPlanId)
        {
            return BadRequest();
        }

        _context.Entry(dailyplan).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DailyPlanExists(dailyplanid))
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

    // POST: api/DailyPlan
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<DailyPlan>> PostDailyPlan(DailyPlan dailyplan)
    {
        _context.DailyPlan.Add(dailyplan);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetDailyPlan", new { dailyplanid = dailyplan.DailyPlanId }, dailyplan);
    }

    // DELETE: api/DailyPlan/5
    [HttpDelete("{dailyplanid}")]
    public async Task<IActionResult> DeleteDailyPlan(int? dailyplanid)
    {
        var dailyplan = await _context.DailyPlan.FindAsync(dailyplanid);
        if (dailyplan == null)
        {
            return NotFound();
        }

        _context.DailyPlan.Remove(dailyplan);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool DailyPlanExists(int? dailyplanid)
    {
        return _context.DailyPlan.Any(e => e.DailyPlanId == dailyplanid);
    }
}
