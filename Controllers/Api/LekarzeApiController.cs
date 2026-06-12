using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.DTOs.Lekarze;
using GabinetStomatologiczny.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers.Api
{
    [ApiController]
    [Route("api/lekarze")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class LekarzeApiController : ControllerBase
    {
        private readonly GabinetContext _context;

        public LekarzeApiController(GabinetContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Lekarz>>> GetAll()
        {
            return Ok(await _context.Lekarze.ToListAsync());
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Lekarz>> GetById(int id)
        {
            var lekarz = await _context.Lekarze.FindAsync(id);
            if (lekarz is null)
                return NotFound();

            return Ok(lekarz);
        }

        [HttpPost]
        public async Task<ActionResult<Lekarz>> Create(LekarzRequestDto request)
        {
            var lekarz = new Lekarz
            {
                ImieNazwisko = request.ImieNazwisko,
                Specjalizacja = request.Specjalizacja
            };

            _context.Lekarze.Add(lekarz);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = lekarz.Id }, lekarz);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, LekarzRequestDto request)
        {
            var lekarz = await _context.Lekarze.FindAsync(id);
            if (lekarz is null)
                return NotFound();

            lekarz.ImieNazwisko = request.ImieNazwisko;
            lekarz.Specjalizacja = request.Specjalizacja;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var lekarz = await _context.Lekarze.FindAsync(id);
            if (lekarz is null)
                return NotFound();

            _context.Lekarze.Remove(lekarz);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
