using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class RotalarController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public RotalarController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var rotalar = await _context.Rotalars
                .Include(r => r.Arac)
                .Include(r => r.Personel)
                .Include(r => r.RotaDetays)
                .OrderByDescending(r => r.Tarih)
                .ToListAsync();

            ViewBag.Araclar = new SelectList(
                await _context.Araclars.Where(a => a.AktifMi == true).OrderBy(a => a.Plaka).ToListAsync(),
                "AracId", "Plaka");

            ViewBag.Personeller = new SelectList(
                await _context.Personellers.OrderBy(p => p.Ad).ToListAsync(),
                "PersonelId", "Ad");

            return View(rotalar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int AracId, int PersonelId, DateOnly Tarih)
        {
            if (AracId == 0 || PersonelId == 0)
            {
                TempData["Error"] = "Araç ve Personel seçimi zorunludur!";
                return RedirectToAction("Index");
            }

            var rota = new Rotalar
            {
                AracId = AracId,
                PersonelId = PersonelId,
                Tarih = Tarih,
                Durum = "Planlandı"
            };

            _context.Rotalars.Add(rota);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Yeni rota başarıyla planlandı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var rota = await _context.Rotalars.FindAsync(id);
            if (rota == null)
            {
                TempData["Error"] = "Rota bulunamadı!";
                return RedirectToAction("Index");
            }

            _context.Rotalars.Remove(rota);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rota silindi.";
            return RedirectToAction("Index");
        }
    }
}
