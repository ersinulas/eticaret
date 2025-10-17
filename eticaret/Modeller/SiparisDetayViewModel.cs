using eticaret.Models;

namespace eticaret.Modeller
{
    public class SiparisDetayViewModel
    {
        public Siparisler Siparis { get; set; }
        public List<UrunDetayDto> Urunler { get; set; }
    }
    public class SiparisListeDto
    {
        public int Id { get; set; }
        public DateOnly? Tarih { get; set; }
        public int? Durum { get; set; }
        public decimal? Toplam { get; set; }
        public decimal? Indirim { get; set; }
        public string IlkGorsel { get; set; }
        public int UrunSayisi { get; set; }
    }
    public class UrunDetayDto
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public decimal Fiyat { get; set; }
        public int Adet { get; set; }
        public string? Renk { get; set; }
        public string? Beden { get; set; }
        public string Gorsel { get; set; }
    }
}
