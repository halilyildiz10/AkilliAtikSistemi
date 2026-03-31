using System.Diagnostics;
using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public HomeController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.BolgeCount = await _context.Bolgelers.CountAsync();
            ViewBag.KonteynerCount = await _context.Konteynerlers.CountAsync();
            ViewBag.AracCount = await _context.Araclars.CountAsync();
            ViewBag.PersonelCount = await _context.Personellers.CountAsync();
            ViewBag.AktifRotaCount = await _context.Rotalars.CountAsync(r => r.Durum == "Planlandı");
            ViewBag.TamamlananRotaCount = await _context.Rotalars.CountAsync(r => r.Durum == "Tamamlandı");

            ViewBag.AcilKonteynerler = await _context.Konteynerlers
                .Include(k => k.Bolge)
                .Where(k => k.DolulukOrani >= 80)
                .OrderByDescending(k => k.DolulukOrani)
                .Take(10)
                .ToListAsync();

            ViewBag.SonRotalar = await _context.Rotalars
                .Include(r => r.Arac)
                .Include(r => r.Personel)
                .OrderByDescending(r => r.Tarih)
                .Take(5)
                .ToListAsync();

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
