using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmKiralama.Data;
using FilmKiralama.Models;

namespace FilmKiralama.Controllers
{
    public class KiralamaController : Controller
    {
        private readonly AppDbContext _context;

        public KiralamaController(AppDbContext context)
        {
            _context = context;
        }

        // Kiralama işlemi
        [HttpPost]
        public async Task<IActionResult> Kirala(int filmId)
        {
            // Giriş yapılmış mı?
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Giris", "Hesap");

            // Film var mı?
            var film = await _context.Filmler.FindAsync(filmId);
            if (film == null)
                return NotFound();

            // Stok var mı?
            if (film.Stok <= 0)
            {
                TempData["Hata"] = "Bu film şu an stokta yok!";
                return RedirectToAction("Detay", "Film", new { id = filmId });
            }

            // Zaten aktif kiralama var mı?
            var aktifKiralama = await _context.Kiralamalar
                .AnyAsync(k => k.KullaniciId == kullaniciId && k.FilmId == filmId && k.AktifMi);

            if (aktifKiralama)
            {
                TempData["Hata"] = "Bu filmi zaten kiraladınız!";
                return RedirectToAction("Detay", "Film", new { id = filmId });
            }

            // Kiralama oluştur
            var kiralama = new Kiralama
            {
                KullaniciId = kullaniciId.Value,
                FilmId = filmId,
                BaslangicTarihi = DateTime.UtcNow,
                BitisTarihi = DateTime.UtcNow.AddDays(3)
            };

            film.Stok--;
            _context.Kiralamalar.Add(kiralama);
            await _context.SaveChangesAsync();

            TempData["Basari"] = $"{film.Baslik} başarıyla kiralandı! 3 gün süreniz var.";
            return RedirectToAction("Kiralamalarim");
        }

        // Kullanıcının kiraladığı filmler
        public async Task<IActionResult> Kiralamalarim()
        {
            var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
            if (kullaniciId == null)
                return RedirectToAction("Giris", "Hesap");

            var kiralamalar = await _context.Kiralamalar
                .Include(k => k.Film)
                .Where(k => k.KullaniciId == kullaniciId)
                .OrderByDescending(k => k.BaslangicTarihi)
                .ToListAsync();

            return View(kiralamalar);
        }
    }
}