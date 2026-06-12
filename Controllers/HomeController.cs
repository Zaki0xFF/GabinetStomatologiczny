using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GabinetStomatologiczny.Models;
using GabinetStomatologiczny.Data;
using GabinetStomatologiczny.Services;
using System.Threading.Tasks;
using System.Linq;

namespace GabinetStomatologiczny.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly GabinetContext _context;
    private readonly IExchangeRateService _exchangeRateService;
    private readonly IWeatherService _weatherService;

    public HomeController(GabinetContext context, IExchangeRateService exchangeRateService, IWeatherService weatherService)
    {
        _context = context;
        _exchangeRateService = exchangeRateService;
        _weatherService = weatherService;
    }

    public async Task<IActionResult> Index()
    {
        var doctorAppointments = await _context.Wizyty
            .Include(a => a.Lekarz)
            .GroupBy(a => a.Lekarz!.ImieNazwisko)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();

        var serviceUsage = await _context.Wizyty
            .Include(a => a.Usluga)
            .GroupBy(a => a.Usluga!.Nazwa)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .ToListAsync();

        ViewBag.DoctorsLabels = doctorAppointments.Select(x => x.Name).ToArray();
        ViewBag.DoctorsData = doctorAppointments.Select(x => x.Count).ToArray();

        ViewBag.ServicesLabels = serviceUsage.Select(x => x.Name).ToArray();
        ViewBag.ServicesData = serviceUsage.Select(x => x.Count).ToArray();

        ViewBag.PatientsCount = await _context.Pacjenci.CountAsync();
        ViewBag.DoctorsCount = await _context.Lekarze.CountAsync();
        ViewBag.AppointmentsCount = await _context.Wizyty.CountAsync();
        ViewBag.Rates = await _exchangeRateService.GetExchangeRatesAsync();
        ViewBag.Weather = await _weatherService.GetCurrentWeatherAsync();

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
