using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.DTOs.Uslugi;
using GabinetStomatologiczny.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers.Api
{
    [ApiController]
    [Route("api/uslugi")]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class UslugiApiController : ControllerBase
    {
        private readonly GabinetContext _context;

        public UslugiApiController(GabinetContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Usluga>>> GetAll()
        {
            return Ok(await _context.Uslugi.ToListAsync());
        }

        [HttpGet("{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<Usluga>> GetById(int id)
        {
            var usluga = await _context.Uslugi.FindAsync(id);
            if (usluga is null)
                return NotFound();

            return Ok(usluga);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UslugaRequestDto request)
        {
            var usluga = new Usluga
            {
                Nazwa = request.Nazwa,
                Cena = request.Cena
            };

            _context.Uslugi.Add(usluga);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = usluga.Id }, usluga);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UslugaRequestDto request)
        {
            var usluga = await _context.Uslugi.FindAsync(id);
            if (usluga is null)
                return NotFound();

            usluga.Nazwa = request.Nazwa;
            usluga.Cena = request.Cena;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var usluga = await _context.Uslugi.FindAsync(id);
            if (usluga is null)
                return NotFound();

            _context.Uslugi.Remove(usluga);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
