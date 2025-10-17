using eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using eticaret.Modeller;
namespace eticaret.Controllers
{
    public class ProfilController : Controller
    {
        private readonly EticaretContext _db;
        public ProfilController(EticaretContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Siparisler()
        {
            int? kullaniciId = HttpContext.Session.GetInt32("UserId");
            if (kullaniciId == null)
            {
                return RedirectToAction("Uye", "Home");
            }

            // Kullanıcının tüm siparişlerini getir
            var siparisler = (from s in _db.Siparislers
                              where s.Musteriid == kullaniciId
                              orderby s.Tarih descending
                              select new SiparisListeDto
                              {
                                  Id = s.Id,
                                  Tarih = s.Tarih,
                                  Durum = s.Durum,
                                  Toplam = s.Toplam,
                                  Indirim = s.Indirim,
                                  // Siparişe ait ilk ürün görseli
                                  IlkGorsel = (from sd in _db.SiparisDetays
                                               join u in _db.Urunlers on sd.Urunid equals u.Id
                                               join g in _db.UrunGorsels on u.Id equals g.Urunid into gorselGrup
                                               from g in gorselGrup.DefaultIfEmpty()
                                               where sd.Siparisid == s.Id && (g.Baslangic == true || g == null)
                                               select g.Ad).FirstOrDefault() ?? "no-image.png",

                                  // Siparişteki toplam ürün adedi
                                  UrunSayisi = _db.SiparisDetays.Count(x => x.Siparisid == s.Id)
                              }).ToList();

            return View(siparisler);
        }
        public IActionResult Detay(int id)
        {
            int? kullaniciId = HttpContext.Session.GetInt32("UserId");
            if (kullaniciId == null)
            {
                return RedirectToAction("Uye", "Home");
            }

            // Ana sipariş bilgisi
            var siparis = _db.Siparislers
                .FirstOrDefault(x => x.Id == id && x.Musteriid == kullaniciId);

            if (siparis == null)
            {
                return RedirectToAction("Listele");
            }

            // Sipariş detayları ve ürün bilgileri + görseller
            var urunler = (from sd in _db.SiparisDetays
                           join u in _db.Urunlers on sd.Urunid equals u.Id
                           join g in _db.UrunGorsels on u.Id equals g.Urunid into gorselGrup
                           from g in gorselGrup.DefaultIfEmpty()
                           where sd.Siparisid == siparis.Id
                                 && (g.Baslangic == true || g == null)
                           select new UrunDetayDto
                           {
                               Id = u.Id,
                               Ad = u.UrunAdi,
                               Fiyat = sd.Fiyat ?? u.Satis,
                               Adet = sd.Adet ?? 1,
                               Renk = sd.Renk,
                               Beden = sd.Beden,
                               Gorsel = g.Ad ?? "no-image.png"
                           }).ToList();

            var viewModel = new SiparisDetayViewModel
            {
                Siparis = siparis,
                Urunler = urunler
            };

            return View(viewModel);
        }
        public IActionResult Sohbet()
        {
            // 1️⃣ Oturum açmış müşterinin ID'si
            // Eğer kimlik sistemi yoksa burayı kendi session yapına göre değiştir.
            int musteriId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));

            // 2️⃣ Müşterinin aktif bir sohbet oturumu var mı kontrol et
            var oturum = _db.SohbetOturumlaris.FirstOrDefault(o => o.MusteriId == musteriId && o.Durum == "Aktif");

            // 3️⃣ Yoksa yeni oturum oluştur
            if (oturum == null)
            {
                oturum = new SohbetOturumlari
                {
                    MusteriId = musteriId,
                    OturumKodu = Guid.NewGuid().ToString(),
                    Durum = "Aktif"

                };
                _db.SohbetOturumlaris.Add(oturum);
                _db.SaveChanges();
            }

            // 4️⃣ Oturuma ait mesajları getir
            var mesajlar = _db.SohbetMesajlaris
                .Where(m => m.OturumId == oturum.Id)
                .OrderBy(t => t.GonderimTarihi)
                .ToList();

            ViewBag.OturumKodu = oturum.OturumKodu;
            ViewBag.MusteriAdi = _db.Misafirs.Where(z => z.Id == musteriId).Select(g => g.Isim).FirstOrDefault() ?? "Müşteri";

            return View(mesajlar);
        }
    }
}
