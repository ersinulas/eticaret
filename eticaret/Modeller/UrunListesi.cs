using eticaret.Models;

namespace eticaret.Modeller
{
    public class UrunListesi
    {
        public List<AnaKategori> Kategorilerim { get; set; }
        public List<Urunler> Urunlerim { get; set; }
        public List<UrunGorsel> UrunGorsellerim { get; set; }
        public List<AltKategori> Altkategorilerim { get; set; }
        public List<UrunDetay>? UrunDetaylarim { get; set; }
        public AnaKategori? SeciliAnaKategori { get; set; }
        public List<AltKategori>? BreadcrumbZincir { get; set; }
        public List<UrunSatisViewModel> EnCokSatanUrunler { get; set; }
    }
    public class UrunSatisViewModel
    {
        public Urunler Urun { get; set; }
        public int ToplamSatis { get; set; }
    }

}
