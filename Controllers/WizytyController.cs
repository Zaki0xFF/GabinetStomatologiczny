using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.Models;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers
{
    [Authorize]
    public class WizytyController : Controller
    {
        private readonly GabinetContext _context;

        public WizytyController(GabinetContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var wizyty = await _context.Wizyty
                .Include(w => w.Lekarz)
                .Include(w => w.Pacjent)
                .Include(w => w.Usluga)
                .ToListAsync();
            return View(wizyty);
        }

        public IActionResult Create()
        {
            ViewData["LekarzId"] = new SelectList(_context.Lekarze, "Id", "ImieNazwisko");
            ViewData["PacjentId"] = new SelectList(_context.Pacjenci, "Id", "ImieNazwisko");
            ViewData["UslugaId"] = new SelectList(_context.Uslugi, "Id", "Nazwa");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Data,OpisLeczenia,PacjentId,LekarzId,UslugaId")] Wizyta wizyta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(wizyta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LekarzId"] = new SelectList(_context.Lekarze, "Id", "ImieNazwisko", wizyta.LekarzId);
            ViewData["PacjentId"] = new SelectList(_context.Pacjenci, "Id", "ImieNazwisko", wizyta.PacjentId);
            ViewData["UslugaId"] = new SelectList(_context.Uslugi, "Id", "Nazwa", wizyta.UslugaId);
            return View(wizyta);
        }
    }
}
