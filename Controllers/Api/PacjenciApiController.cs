using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.DTOs.Pacjenci;
using GabinetStomatologiczny.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers.Api
{
    [ApiController]
    [Route("api/pacjenci")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class PacjenciApiController : ControllerBase
    {
        private readonly GabinetContext _context;

        public PacjenciApiController(GabinetContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Pacjent>>> GetAll()
        {
            return Ok(await _context.Pacjenci.ToListAsync());
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Pacjent>> GetById(int id)
        {
            var pacjent = await _context.Pacjenci.FindAsync(id);
            if (pacjent is null)
                return NotFound();

            return Ok(pacjent);
        }

        [HttpPost]
        public async Task<ActionResult<Pacjent>> Create(PacjentRequestDto request)
        {
            var pacjent = new Pacjent
            {
                ImieNazwisko = request.ImieNazwisko,
                Telefon = request.Telefon
            };

            _context.Pacjenci.Add(pacjent);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = pacjent.Id }, pacjent);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, PacjentRequestDto request)
        {
            var pacjent = await _context.Pacjenci.FindAsync(id);
            if (pacjent is null)
                return NotFound();

            pacjent.ImieNazwisko = request.ImieNazwisko;
            pacjent.Telefon = request.Telefon;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var pacjent = await _context.Pacjenci.FindAsync(id);
            if (pacjent is null)
                return NotFound();

            _context.Pacjenci.Remove(pacjent);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
