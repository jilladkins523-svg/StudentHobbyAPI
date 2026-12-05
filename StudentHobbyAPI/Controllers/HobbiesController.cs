using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentHobbyAPI.Models;
using StudentHobbyAPI.Data;

[Route("api/[controller]")]
[ApiController]
public class HobbiesController : ControllerBase
{
    private readonly AppDbContext _context;
    public HobbiesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{id?}")]
    public async Task<IActionResult> GetHobby(int? id)
    {
        if (id == null || id == 0)
        {
            return Ok(await _context.Hobbies
                .OrderBy(h => h.Id)
                .Take(5)
                .ToListAsync());
        }

        var hobby = await _context.Hobbies.FindAsync(id);

        if (hobby == null)
        {
            return NotFound();
        }

        return Ok(hobby);
    }

    // PUT: api/Hobby/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutHobby(int? id, Hobby hobby)
    {
        if (id != hobby.Id)
        {
            return BadRequest();
        }

        _context.Entry(hobby).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!HobbyExists(id))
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

    // POST: api/Hobby
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Hobby>> PostHobby(Hobby hobby)
    {
        _context.Hobbies.Add(hobby);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetHobby", new { id = hobby.Id }, hobby);
    }

    // DELETE: api/Hobby/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHobby(int? id)
    {
        var hobby = await _context.Hobbies.FindAsync(id);
        if (hobby == null)
        {
            return NotFound();
        }

        _context.Hobbies.Remove(hobby);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool HobbyExists(int? id)
    {
        return _context.Hobbies.Any(e => e.Id == id);
    }
}
