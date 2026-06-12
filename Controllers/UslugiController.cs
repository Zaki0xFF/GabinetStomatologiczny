using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.Models;
using GabinetStomatologiczny.Services;
using System.Threading.Tasks;

namespace GabinetStomatologiczny.Controllers
{
    [Authorize]
    public class UslugiController : Controller
    {
        private readonly GabinetContext _context;
        private readonly IExchangeRateService _exchangeRateService;

        public UslugiController(GabinetContext context, IExchangeRateService exchangeRateService)
        {
            _context = context;
            _exchangeRateService = exchangeRateService;
        }

        public async Task<IActionResult> Index()
        {
            var uslugi = await _context.Uslugi.ToListAsync();
            ViewBag.Rates = await _exchangeRateService.GetExchangeRatesAsync();
            return View(uslugi);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nazwa,Cena")] Usluga usluga)
        {
            if (ModelState.IsValid)
            {
                _context.Add(usluga);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(usluga);
        }
    }
}
