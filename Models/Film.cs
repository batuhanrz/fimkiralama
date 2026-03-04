namespace FilmKiralama.Models
{
    public class Film
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Tur { get; set; } = string.Empty;
        public int Yil { get; set; }
        public int Stok { get; set; }
        public decimal GunlukFiyat { get; set; }
        public string Aciklama { get; set; } = string.Empty;
    }
}