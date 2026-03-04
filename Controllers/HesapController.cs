using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmKiralama.Data;
using FilmKiralama.Models;

namespace FilmKiralama.Controllers
{
    public class HesapController : Controller
    {
        private readonly AppDbContext _context;

        public HesapController(AppDbContext context)
        {
            _context = context;
        }

        // Kayıt sayfası
        public IActionResult Kayit() => View();

        [HttpPost]
        public async Task<IActionResult> Kayit(string ad, string soyad, string email, string sifre)
        {
            if (await _context.Kullanicilar.AnyAsync(k => k.Email == email))
            {
                ViewBag.Hata = "Bu email zaten kayıtlı!";
                return View();
            }

            var kullanici = new Kullanici
            {
                Ad = ad,
                Soyad = soyad,
                Email = email,
                SifreHash = BCrypt.Net.BCrypt.HashPassword(sifre)
            };

            _context.Kullanicilar.Add(kullanici);
            await _context.SaveChangesAsync();

            return RedirectToAction("Giris");
        }

        // Giriş sayfası
        public IActionResult Giris() => View();

        [HttpPost]
        public async Task<IActionResult> Giris(string email, string sifre)
        {
            var kullanici = await _context.Kullanicilar
                .FirstOrDefaultAsync(k => k.Email == email);

            if (kullanici == null || !BCrypt.Net.BCrypt.Verify(sifre, kullanici.SifreHash))
            {
                ViewBag.Hata = "Email veya şifre hatalı!";
                return View();
            }

            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);
            HttpContext.Session.SetString("KullaniciAd", kullanici.Ad);

            return RedirectToAction("Index", "Film");
        }

        // Çıkış
        public IActionResult Cikis()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Film");
        }
    }
}