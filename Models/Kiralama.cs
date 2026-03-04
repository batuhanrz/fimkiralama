namespace FilmKiralama.Models
{
    public class Kiralama
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int FilmId { get; set; }
        public DateTime BaslangicTarihi { get; set; } = DateTime.Now;
        public DateTime BitisTarihi { get; set; }
        public bool AktifMi { get; set; } = true;

        // İlişkiler
        public Kullanici? Kullanici { get; set; }
        public Film? Film { get; set; }
    }
}