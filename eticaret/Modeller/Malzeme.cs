using eticaret.Models;

namespace eticaret.Modeller
{
    public class Malzeme
    {
        public List<Urunler> Urunlerim { get; set; }
        public List<UrunGorsel> UrunGorsellerim { get; set; }
        public List<UrunDetay>? UrunDetaylarim { get; set; }
    }
}
