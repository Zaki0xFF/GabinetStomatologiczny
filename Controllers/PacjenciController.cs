using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.Models;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers
{
    [Authorize]
    public class PacjenciController : Controller
    {
        private readonly GabinetContext _context;

        public PacjenciController(GabinetContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pacjenci = await _context.Pacjenci.ToListAsync();
            return View(pacjenci);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pacjent = await _context.Pacjenci.FirstOrDefaultAsync(m => m.Id == id);
            if (pacjent == null) return NotFound();

            return View(pacjent);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ImieNazwisko,Telefon")] Pacjent pacjent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pacjent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(pacjent);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pacjent = await _context.Pacjenci.FindAsync(id);
            if (pacjent == null) return NotFound();
            return View(pacjent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ImieNazwisko,Telefon")] Pacjent pacjent)
        {
            if (id != pacjent.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pacjent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PacjentExists(pacjent.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pacjent);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pacjent = await _context.Pacjenci.FirstOrDefaultAsync(m => m.Id == id);
            if (pacjent == null) return NotFound();

            return View(pacjent);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pacjent = await _context.Pacjenci.FindAsync(id);
            if (pacjent != null)
            {
                _context.Pacjenci.Remove(pacjent);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PacjentExists(int id)
        {
            return _context.Pacjenci.Any(e => e.Id == id);
        }
    }
}
