using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class BolgelerController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public BolgelerController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bolgeler = await _context.Bolgelers
                .Include(b => b.Konteynerlers)
                .OrderBy(b => b.BolgeAdi)
                .ToListAsync();
            return View(bolgeler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bolgeler model)
        {
            if (string.IsNullOrWhiteSpace(model.BolgeAdi))
            {
                TempData["Error"] = "Bölge adı boş bırakılamaz!";
                return RedirectToAction("Index");
            }

            _context.Bolgelers.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{model.BolgeAdi}' bölgesi başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var bolge = await _context.Bolgelers.FindAsync(id);
            if (bolge == null)
            {
                TempData["Error"] = "Bölge bulunamadı!";
                return RedirectToAction("Index");
            }

            var konteynerVar = await _context.Konteynerlers.AnyAsync(k => k.BolgeId == id);
            if (konteynerVar)
            {
                TempData["Error"] = "Bu bölgeye ait konteynerler var. Önce konteynerleri siliniz!";
                return RedirectToAction("Index");
            }

            _context.Bolgelers.Remove(bolge);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{bolge.BolgeAdi}' bölgesi silindi.";
            return RedirectToAction("Index");
        }
    }
}
