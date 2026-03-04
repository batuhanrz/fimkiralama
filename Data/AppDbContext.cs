using Microsoft.EntityFrameworkCore;
using FilmKiralama.Models;

namespace FilmKiralama.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Kiralama> Kiralamalar { get; set; }
    }
}