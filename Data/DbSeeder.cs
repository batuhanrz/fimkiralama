using FilmKiralama.Models;

namespace FilmKiralama.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Filmler.Any()) return; // Zaten veri varsa ekleme

            var filmler = new List<Film>
            {
                new Film { Baslik = "Inception", Tur = "Bilim Kurgu", Yil = 2010, Stok = 5, GunlukFiyat = 15, Aciklama = "Rüya içinde rüya." },
                new Film { Baslik = "The Dark Knight", Tur = "Aksiyon", Yil = 2008, Stok = 4, GunlukFiyat = 15, Aciklama = "Batman ve Joker'in mücadelesi." },
                new Film { Baslik = "Interstellar", Tur = "Bilim Kurgu", Yil = 2014, Stok = 3, GunlukFiyat = 20, Aciklama = "Uzay ve zaman yolculuğu." },
                new Film { Baslik = "The Godfather", Tur = "Dram", Yil = 1972, Stok = 2, GunlukFiyat = 10, Aciklama = "Bir mafya ailesinin hikayesi." },
                new Film { Baslik = "Pulp Fiction", Tur = "Suç", Yil = 1994, Stok = 3, GunlukFiyat = 12, Aciklama = "Birbirine bağlı suç hikayeleri." },
                new Film { Baslik = "The Matrix", Tur = "Bilim Kurgu", Yil = 1999, Stok = 6, GunlukFiyat = 12, Aciklama = "Simülasyon evreni." },
                new Film { Baslik = "Forrest Gump", Tur = "Dram", Yil = 1994, Stok = 4, GunlukFiyat = 10, Aciklama = "Sıradan bir adamın olağanüstü hayatı." },
                new Film { Baslik = "The Shawshank Redemption", Tur = "Dram", Yil = 1994, Stok = 3, GunlukFiyat = 10, Aciklama = "Umut ve özgürlük hikayesi." },
                new Film { Baslik = "Gladiator", Tur = "Aksiyon", Yil = 2000, Stok = 5, GunlukFiyat = 12, Aciklama = "Roma'da bir gladyatörün intikamı." },
                new Film { Baslik = "The Lion King", Tur = "Animasyon", Yil = 1994, Stok = 7, GunlukFiyat = 8, Aciklama = "Bir aslanın büyüme hikayesi." }
            };

            context.Filmler.AddRange(filmler);
            context.SaveChanges();
        }
    }
}