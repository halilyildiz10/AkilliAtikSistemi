using AkilliAtikSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AkilliAtikSistemi.Controllers
{
    public class PersonellerController : Controller
    {
        private readonly AtikToplamaDbContext _context;

        public PersonellerController(AtikToplamaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var personeller = await _context.Personellers
                .OrderBy(p => p.Ad)
                .ThenBy(p => p.Soyad)
                .ToListAsync();
            return View(personeller);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Personeller model)
        {
            if (string.IsNullOrWhiteSpace(model.Ad) || string.IsNullOrWhiteSpace(model.Soyad))
            {
                TempData["Error"] = "Ad ve Soyad alanları zorunludur!";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(model.Rol))
                model.Rol = "Şoför";

            _context.Personellers.Add(model);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{model.Ad} {model.Soyad}' personeli başarıyla eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var personel = await _context.Personellers.FindAsync(id);
            if (personel == null)
            {
                TempData["Error"] = "Personel bulunamadı!";
                return RedirectToAction("Index");
            }

            _context.Personellers.Remove(personel);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{personel.Ad} {personel.Soyad}' personeli silindi.";
            return RedirectToAction("Index");
        }
    }
}
