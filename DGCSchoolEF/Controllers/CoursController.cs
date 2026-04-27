using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DGCSchoolEF.Data;
using DGCSchoolEF.Models;

namespace DGCSchoolEF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CoursController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCours()
        {
            return await _context.Cours
                .Include(c => c.Professeurs)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cours>> GetCours(int id)
        {
            var cours = await _context.Cours
                .Include(c => c.Professeurs)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cours == null)
                return NotFound();

            return cours;
        }

        [HttpPost]
        public async Task<ActionResult<Cours>> PostCours(Cours cours)
        {
            _context.Cours.Add(cours);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCours), new { id = cours.Id }, cours);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCours(int id, Cours cours)
        {
            if (id != cours.Id)
                return BadRequest();

            _context.Entry(cours).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCours(int id)
        {
            var cours = await _context.Cours.FindAsync(id);

            if (cours == null)
                return NotFound();

            _context.Cours.Remove(cours);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}