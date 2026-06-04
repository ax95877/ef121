using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using efcore.Model;
using efcore.Data;

[Route("api/[controller]")]
[ApiController]
public class CountriesController : ControllerBase
{
    private readonly BooksContext _context;
    public CountriesController(BooksContext context)
    {
        _context = context;
    }

    // GET: api/Country
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Country>>> GetCountry()
    {
        return await _context.countries
            .Include(country=>country.capital)
            .ToListAsync();
    }

    // GET: api/Country/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Country>> GetCountry(int id)
    {
        var country = await _context.countries.FindAsync(id);

        if (country == null)
        {
            return NotFound();
        }

        return country;
    }

    // PUT: api/Country/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCountry(int? id, Country country)
    {
        if (id != country.id)
        {
            return BadRequest();
        }

        _context.Entry(country).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CountryExists(id))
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

    // POST: api/Country
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Country>> PostCountry(Country country)
    {
        _context.countries.Add(country);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCountry", new { id = country.id }, country);
    }

    // DELETE: api/Country/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCountry(int? id)
    {
        var country = await _context.countries.FindAsync(id);
        if (country == null)
        {
            return NotFound();
        }

        _context.countries.Remove(country);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CountryExists(int? id)
    {
        return _context.countries.Any(e => e.id == id);
    }
}
