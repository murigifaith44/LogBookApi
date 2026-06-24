using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LogBookApi.Models;
using LogBookApi.Data;

[Route("api/[controller]")]
[ApiController]
public class StationsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public StationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Station
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Station>>> GetStation()
    {
        return await _context.Station.ToListAsync();
    }

    // GET: api/Station/5
    [HttpGet("{stationid}")]
    public async Task<ActionResult<Station>> GetStation(int stationid)
    {
        var station = await _context.Station.FindAsync(stationid);

        if (station == null)
        {
            return NotFound();
        }

        return station;
    }

    // PUT: api/Station/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{stationid}")]
    public async Task<IActionResult> PutStation(int? stationid, Station station)
    {
        if (stationid != station.StationId)
        {
            return BadRequest();
        }

        _context.Entry(station).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!StationExists(stationid))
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

    // POST: api/Station
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Station>> PostStation(Station station)
    {
        _context.Station.Add(station);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetStation", new { stationid = station.StationId }, station);
    }

    // DELETE: api/Station/5
    [HttpDelete("{stationid}")]
    public async Task<IActionResult> DeleteStation(int? stationid)
    {
        var station = await _context.Station.FindAsync(stationid);
        if (station == null)
        {
            return NotFound();
        }

        _context.Station.Remove(station);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool StationExists(int? stationid)
    {
        return _context.Station.Any(e => e.StationId == stationid);
    }
}
