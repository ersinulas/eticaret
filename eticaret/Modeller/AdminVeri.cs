using eticaret.Models;

namespace eticaret.Modeller
{
    public class AdminVeri
    {
        public int KullaniciSayisi { get; set; }
        public int GunlukSatis { get; set; }
        public int? ZiyaretciSayisi { get; set; }
        public decimal? ToplamKazanc { get; set; }
        public List<Siparisler> SiparisListesi { get; set; }


    }
}
