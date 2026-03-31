using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class SoforController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public SoforController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? personelId)
        {
            // Şoför listesi (dropdown)
            ViewBag.Soforler = new SelectList(
                await _context.Personellers
                    .Where(p => p.Rol == "Şoför")
                    .OrderBy(p => p.Ad)
                    .Select(p => new { p.PersonelId, AdSoyad = p.Ad + " " + p.Soyad })
                    .ToListAsync(),
                "PersonelId", "AdSoyad", personelId);

            ViewBag.SeciliPersonelId = personelId;

            if (personelId.HasValue)
            {
                var rota = await _context.Rotalars
                    .Include(r => r.Arac)
                    .Include(r => r.Personel)
                    .Include(r => r.RotaDetays)
                        .ThenInclude(d => d.Konteyner)
                            .ThenInclude(k => k.Bolge)
                    .Where(r => r.PersonelId == personelId.Value && r.Durum == "Planlandı")
                    .OrderByDescending(r => r.Tarih)
                    .FirstOrDefaultAsync();

                ViewBag.AktifRota = rota;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bosalt(int rotaDetayId, int personelId)
        {
            var detay = await _context.RotaDetays
                .Include(d => d.Konteyner)
                .FirstOrDefaultAsync(d => d.RotaDetayId == rotaDetayId);

            if (detay == null)
            {
                TempData["Error"] = "Rota detayı bulunamadı!";
                return RedirectToAction("Index", new { personelId });
            }

            detay.ToplandiMi = true;
            detay.Konteyner.DolulukOrani = 0;
            detay.Konteyner.SonBosaltilmaTarihi = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Konteyner #{detay.KonteynerId} başarıyla boşaltıldı.";
            return RedirectToAction("Index", new { personelId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tamamla(int rotaId, int personelId)
        {
            var rota = await _context.Rotalars.FindAsync(rotaId);
            if (rota == null)
            {
                TempData["Error"] = "Rota bulunamadı!";
                return RedirectToAction("Index", new { personelId });
            }

            rota.Durum = "Tamamlandı";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Rota başarıyla tamamlandı!";
            return RedirectToAction("Index", new { personelId });
        }
    }
}
