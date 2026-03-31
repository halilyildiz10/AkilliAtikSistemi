using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class AraclarController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public AraclarController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var araclar = await _context.Araclars
                .OrderBy(a => a.Plaka)
                .ToListAsync();
            return View(araclar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Araclar model)
        {
            if (string.IsNullOrWhiteSpace(model.Plaka))
            {
                TempData["Error"] = "Plaka boş bırakılamaz!";
                return RedirectToAction("Index");
            }

            var exists = await _context.Araclars.AnyAsync(a => a.Plaka == model.Plaka);
            if (exists)
            {
                TempData["Error"] = "Bu plaka zaten kayıtlı!";
                return RedirectToAction("Index");
            }

            model.AktifMi = true;
            _context.Araclars.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{model.Plaka}' plakalı araç başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var arac = await _context.Araclars.FindAsync(id);
            if (arac == null)
            {
                TempData["Error"] = "Araç bulunamadı!";
                return RedirectToAction("Index");
            }

            _context.Araclars.Remove(arac);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{arac.Plaka}' plakalı araç silindi.";
            return RedirectToAction("Index");
        }
    }
}
