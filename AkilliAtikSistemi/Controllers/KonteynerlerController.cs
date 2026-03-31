using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class KonteynerlerController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public KonteynerlerController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var konteynerler = await _context.Konteynerlers
                .Include(k => k.Bolge)
                .OrderBy(k => k.Bolge.BolgeAdi)
                .ThenBy(k => k.KonteynerId)
                .ToListAsync();

            ViewBag.Bolgeler = new SelectList(
                await _context.Bolgelers.OrderBy(b => b.BolgeAdi).ToListAsync(),
                "BolgeId", "BolgeAdi");

            return View(konteynerler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Konteynerler model)
        {
            if (model.Kapasite <= 0)
            {
                TempData["Error"] = "Kapasite sıfırdan büyük olmalıdır!";
                return RedirectToAction("Index");
            }

            model.DolulukOrani = 0;
            model.SonBosaltilmaTarihi = null;

            _context.Konteynerlers.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Konteyner başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var konteyner = await _context.Konteynerlers.FindAsync(id);
            if (konteyner == null)
            {
                TempData["Error"] = "Konteyner bulunamadı!";
                return RedirectToAction("Index");
            }

            _context.Konteynerlers.Remove(konteyner);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Konteyner başarıyla silindi.";
            return RedirectToAction("Index");
        }
    }
}
