using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.DTOs.Wizyty;
using GabinetStomatologiczny.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers.Api
{
    [ApiController]
    [Route("api/wizyty")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class WizytyApiController : ControllerBase
    {
        private readonly GabinetContext _context;

        public WizytyApiController(GabinetContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Wizyta>>> GetAll()
        {
            var wizyty = await _context.Wizyty
                .Include(w => w.Pacjent)
                .Include(w => w.Lekarz)
                .Include(w => w.Usluga)
                .ToListAsync();
            return Ok(wizyty);
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Wizyta>> GetById(int id)
        {
            var wizyta = await _context.Wizyty
                .Include(w => w.Pacjent)
                .Include(w => w.Lekarz)
                .Include(w => w.Usluga)
                .FirstOrDefaultAsync(w => w.Id == id);

            if (wizyta is null)
                return NotFound();

            return Ok(wizyta);
        }

        [HttpPost]
        public async Task<ActionResult<Wizyta>> Create(WizytaRequestDto request)
        {
            var relationExists = await _context.Pacjenci.AnyAsync(p => p.Id == request.PacjentId)
                                 && await _context.Lekarze.AnyAsync(l => l.Id == request.LekarzId)
                                 && await _context.Uslugi.AnyAsync(u => u.Id == request.UslugaId);

            if (!relationExists)
                return BadRequest(new { message = "Niepoprawne powiązania Pacjent/Lekarz/Usługa" });

            var wizyta = new Wizyta
            {
                Data = request.Data,
                OpisLeczenia = request.OpisLeczenia,
                PacjentId = request.PacjentId,
                LekarzId = request.LekarzId,
                UslugaId = request.UslugaId
            };

            _context.Wizyty.Add(wizyta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = wizyta.Id }, wizyta);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, WizytaRequestDto request)
        {
            var wizyta = await _context.Wizyty.FindAsync(id);
            if (wizyta is null)
                return NotFound();

            var relationExists = await _context.Pacjenci.AnyAsync(p => p.Id == request.PacjentId)
                                 && await _context.Lekarze.AnyAsync(l => l.Id == request.LekarzId)
                                 && await _context.Uslugi.AnyAsync(u => u.Id == request.UslugaId);

            if (!relationExists)
                return BadRequest(new { message = "Niepoprawne powiązania Pacjent/Lekarz/Usługa" });

            wizyta.Data = request.Data;
            wizyta.OpisLeczenia = request.OpisLeczenia;
            wizyta.PacjentId = request.PacjentId;
            wizyta.LekarzId = request.LekarzId;
            wizyta.UslugaId = request.UslugaId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var wizyta = await _context.Wizyty.FindAsync(id);
            if (wizyta is null)
                return NotFound();

            _context.Wizyty.Remove(wizyta);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
