using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DGCSchoolEF.Data;
using DGCSchoolEF.Models;

namespace DGCSchoolEF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesseursController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfesseursController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Professeur>>> GetProfesseurs()
        {
            return await _context.Professeurs
                .Include(p => p.Cours)
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Professeur>> GetProfesseur(int id)
        {
            var professeur = await _context.Professeurs
                .Include(p => p.Cours)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (professeur == null)
                return NotFound();

            return professeur;
        }

        [HttpPost]
        public async Task<ActionResult<Professeur>> PostProfesseur(Professeur professeur)
        {
            _context.Professeurs.Add(professeur);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProfesseur), new { id = professeur.Id }, professeur);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProfesseur(int id, Professeur professeur)
        {
            if (id != professeur.Id)
                return BadRequest();

            _context.Entry(professeur).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfesseur(int id)
        {
            var professeur = await _context.Professeurs.FindAsync(id);

            if (professeur == null)
                return NotFound();

            _context.Professeurs.Remove(professeur);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}