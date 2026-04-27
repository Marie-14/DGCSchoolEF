using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DGCSchoolEF.Data;
using DGCSchoolEF.Models;

namespace DGCSchoolEF.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscriptionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InscriptionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptions()
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Cours)
                .ToListAsync();
        }

        [HttpGet("{etudiantId}/{coursId}")]
        public async Task<ActionResult<Inscription>> GetInscription(int etudiantId, int coursId)
        {
            var inscription = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Cours)
                .FirstOrDefaultAsync(i => i.EtudiantId == etudiantId && i.CoursId == coursId);

            if (inscription == null)
                return NotFound();

            return inscription;
        }

        [HttpPost]
        public async Task<ActionResult<Inscription>> PostInscription(Inscription inscription)
        {
            _context.Inscriptions.Add(inscription);
            await _context.SaveChangesAsync();

            return Ok(inscription);
        }

        [HttpDelete("{etudiantId}/{coursId}")]
        public async Task<IActionResult> DeleteInscription(int etudiantId, int coursId)
        {
            var inscription = await _context.Inscriptions
                .FindAsync(etudiantId, coursId);

            if (inscription == null)
                return NotFound();

            _context.Inscriptions.Remove(inscription);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}