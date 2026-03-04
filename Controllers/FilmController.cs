using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FilmKiralama.Data;

namespace FilmKiralama.Controllers
{
    public class FilmController : Controller
    {
        private readonly AppDbContext _context;

        public FilmController(AppDbContext context)
        {
            _context = context;
        }

        // Film listesi sayfası
        public async Task<IActionResult> Index(string ara)
        {
            var filmler = _context.Filmler.AsQueryable();

            if (!string.IsNullOrEmpty(ara))
            {
                filmler = filmler.Where(f => f.Baslik.Contains(ara) || f.Tur.Contains(ara));
            }

            ViewBag.Ara = ara;
            return View(await filmler.ToListAsync());
        }

        // Film detay sayfası
        public async Task<IActionResult> Detay(int id)
        {
            var film = await _context.Filmler.FirstOrDefaultAsync(f => f.Id == id);
            if (film == null) return NotFound();
            return View(film);
        }
    }
}
