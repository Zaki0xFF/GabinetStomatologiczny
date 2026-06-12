using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.Models;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers
{
    [Authorize]
    public class LekarzeController : Controller
    {
        private readonly GabinetContext _context;

        public LekarzeController(GabinetContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lekarze = await _context.Lekarze.ToListAsync();
            return View(lekarze);
        }
        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ImieNazwisko,Specjalizacja")] Lekarz lekarz)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lekarz);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(lekarz);
        }
    }
}
