using eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.IO;
namespace eticaret.Controllers
{
    public class SepetController : Controller
    {
        private readonly EticaretContext _db;
        public SepetController(EticaretContext db)
        {
            _db = db;

        }
        [HttpPost]
        public JsonResult Ekle(int urunId, int adet, string renk, string beden)
        {
            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var urunler = sepet.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList();

            bool bulundu = false;

            for (int i = 0; i < urunler.Count; i++)
            {
                var parcalar = urunler[i].Split('|');
                if (parcalar.Length == 4)
                {
                    int mevcutUrunId = int.Parse(parcalar[0]);
                    int mevcutAdet = int.Parse(parcalar[1]);
                    string mevcutRenk = parcalar[2];
                    string mevcutBeden = parcalar[3];

                    // Eğer aynı ürün, renk, beden geldiyse
                    if (mevcutUrunId == urunId && mevcutRenk == renk && mevcutBeden == beden)
                    {
                        mevcutAdet += adet; // sadece adet artır
                        urunler[i] = $"{urunId}|{mevcutAdet}|{renk}|{beden}";
                        bulundu = true;
                        break;
                    }
                }
            }

            // Eğer listede yoksa yeni satır ekle
            if (!bulundu)
            {
                urunler.Add($"{urunId}|{adet}|{renk}|{beden}");
            }

            // Yeni string’i session’a yaz
            string yeniSepet = string.Join(";", urunler) + ";";
            HttpContext.Session.SetString("Sepet", yeniSepet);

            // Sepette toplam ürün adedi (kaç farklı ürün varsa değil, toplam adet)
            int toplamAdet = urunler.Sum(u => int.Parse(u.Split('|')[1]));

            return Json(new { basarili = true, urunSayisi = toplamAdet });
        }

        public IActionResult Index()
        {
            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var urunler = sepet.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList();

            var model = new List<(Urunler Urun, int Adet, string Renk, string Beden, string Gorsel)>();

            foreach (var u in urunler)
            {
                var parts = u.Split('|');
                if (parts.Length == 4)
                {
                    int urunId = int.Parse(parts[0]);
                    int adet = int.Parse(parts[1]);
                    string renk = parts[2];
                    string beden = parts[3].Replace("-btn", "");

                    var urun = _db.Urunlers.FirstOrDefault(x => x.Id == urunId);
                    if (urun != null)
                    {
                        // Görseli çek → başlangıç olan varsa onu kullan
                        var gorsel = _db.UrunGorsels.FirstOrDefault(g => g.Urunid == urunId && g.Baslangic == true)?.Ad
                                     ?? "no-image.png";

                        model.Add((urun, adet, renk, beden, gorsel));
                    }
                }
            }

            // aynı ürün+renk+bedenleri grupla → tek satırda adetleri topla
            var grouped = model
                .GroupBy(m => new { m.Urun.Id, m.Renk, m.Beden })
                .Select(g => (g.First().Urun,
                              g.Sum(x => x.Adet),
                              g.Key.Renk,
                              g.Key.Beden,
                              g.First().Gorsel))
                .ToList();

            return View(grouped);
        }



        [HttpPost]
        public JsonResult Guncelle(int urunId, int adet, string renk, string beden)
        {
            // Session'dan sepeti al
            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var satirlar = sepet.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

            decimal satirToplam = 0;
            decimal birimFiyat = 0;

            // Gelen beden normalize edilir (boş veya '-btn' olabilir)
            beden = (beden ?? "").Replace("-btn", "").Trim();
            renk = (renk ?? "").Trim();

            // Satırı bul ve güncelle
            bool bulundu = false;

            for (int i = 0; i < satirlar.Count; i++)
            {
                var parts = satirlar[i].Split('|');
                if (parts.Length != 4) continue;

                int mevcutId = int.Parse(parts[0]);
                string mevcutRenk = (parts[2] ?? "").Trim();
                string mevcutBeden = (parts[3] ?? "").Replace("-btn", "").Trim();

                if (mevcutId == urunId &&
                    mevcutRenk.Equals(renk, StringComparison.OrdinalIgnoreCase) &&
                    mevcutBeden.Equals(beden, StringComparison.OrdinalIgnoreCase))
                {
                    var urun = _db.Urunlers.FirstOrDefault(x => x.Id == urunId);
                    if (urun != null)
                    {
                        birimFiyat = urun.IndirimliFiyat ?? urun.Satis;
                        satirToplam = birimFiyat * adet;
                    }

                    satirlar[i] = $"{urunId}|{adet}|{renk}|{beden}";
                    bulundu = true;
                    break;
                }
            }

            // Eğer hiçbir satır eşleşmediyse, yeni ekle
            if (!bulundu)
            {
                var urun = _db.Urunlers.FirstOrDefault(x => x.Id == urunId);
                if (urun != null)
                {
                    birimFiyat = urun.IndirimliFiyat ?? urun.Satis;
                    satirToplam = birimFiyat * adet;
                }

                satirlar.Add($"{urunId}|{adet}|{renk}|{beden}");
            }

            // Güncellenmiş Session'ı kaydet
            HttpContext.Session.SetString("Sepet", string.Join(";", satirlar));

            // 🔹 Tüm toplamları yeniden hesapla
            decimal araToplam = 0;
            int toplamAdet = 0;

            foreach (var s in satirlar)
            {
                var p = s.Split('|');
                if (p.Length != 4) continue;

                int id = int.Parse(p[0]);
                int adetMiktar = int.Parse(p[1]);
                var urun = _db.Urunlers.FirstOrDefault(x => x.Id == id);
                if (urun == null) continue;

                decimal fiyat = urun.IndirimliFiyat ?? urun.Satis;
                araToplam += fiyat * adetMiktar;
                toplamAdet += adetMiktar;
            }

            decimal genelToplam = araToplam;

            // 🔹 Eğer satır toplam hâlâ 0 ise ürün fiyatını yeniden al
            if (satirToplam <= 0)
            {
                var urun = _db.Urunlers.FirstOrDefault(x => x.Id == urunId);
                if (urun != null)
                {
                    birimFiyat = urun.IndirimliFiyat ?? urun.Satis;
                    satirToplam = birimFiyat * adet;
                }
            }

            return Json(new
            {
                basarili = true,
                urunSayisi = toplamAdet,
                araToplam = Math.Round(araToplam, 2),
                genelToplam = Math.Round(genelToplam, 2),
                satirToplam = Math.Round(satirToplam, 2),
                birimFiyat = Math.Round(birimFiyat, 2)
            });
        }





        [HttpPost]
        public JsonResult Sil(int urunId, string renk, string beden)
        {
            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var urunler = sepet.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList();

            urunler.RemoveAll(u =>
            {
                var p = u.Split('|');
                return p.Length == 4 &&
                       int.Parse(p[0]) == urunId &&
                       p[2] == renk &&
                       p[3].Replace("-btn", "") == beden;
            });

            HttpContext.Session.SetString("Sepet", string.Join(";", urunler) + ";");

            var grouped = urunler.Select(u =>
            {
                var p = u.Split('|');
                int id = int.Parse(p[0]);
                int q = int.Parse(p[1]);
                var urun = _db.Urunlers.Find(id);
                decimal fiyat = urun.IndirimliFiyat ?? urun.Satis;
                return (id, q, fiyat);
            });

            int toplamAdet = grouped.Sum(x => x.q);
            decimal araToplam = grouped.Sum(x => x.q * x.fiyat);

            return Json(new { basarili = true, urunSayisi = toplamAdet, araToplam, genelToplam = araToplam });
        }

        [HttpPost]
        public JsonResult Kupon(string kuponKodu)
        {
            // basit örnek: %10 indirim
            decimal indirim = 0;
            bool basarili = false;

            if (kuponKodu == "INDIRIM10")
            {
                basarili = true;
                indirim = 0.10m; // %10
            }

            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var urunler = sepet.Split(";", StringSplitOptions.RemoveEmptyEntries).ToList();

            var grouped = urunler.Select(u =>
            {
                var p = u.Split('|');
                int id = int.Parse(p[0]);
                int q = int.Parse(p[1]);
                var urun = _db.Urunlers.Find(id);
                decimal fiyat = urun.IndirimliFiyat ?? urun.Satis;
                return (id, q, fiyat);
            });

            decimal araToplam = grouped.Sum(x => x.q * x.fiyat);
            decimal indirimTutar = basarili ? araToplam * indirim : 0;
            decimal genelToplam = araToplam - indirimTutar;

            return Json(new { basarili, indirim = indirimTutar, genelToplam });
        }
        public IActionResult Satinalma()
        {
            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            decimal toplam = 0;
            var urunler = sepet.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var s in urunler)
            {
                var p = s.Split('|');
                if (p.Length == 4)
                {
                    int id = int.Parse(p[0]);
                    int adet = int.Parse(p[1]);
                    var urun = _db.Urunlers.Find(id);
                    if (urun != null)
                        toplam += (urun.IndirimliFiyat ?? urun.Satis) * adet;
                }
            }

            ViewBag.ToplamTutar = toplam.ToString("N2") + " ₺";

            // Oturumdan Misafir ID al
            int? misafirId = HttpContext.Session.GetInt32("UserId");
            ViewBag.MisafirId = misafirId;

            if (misafirId != null)
            {
                var adresler = _db.Adreslers
                    .Where(a => a.MisafirId == misafirId)
                    .ToList();

                ViewBag.Adresler = adresler;
            }

            return View();

        }
        public IActionResult Onay()
        {
            int? misafirid=HttpContext.Session.GetInt32("UserId");
            if (misafirid == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var siparisekle=new Siparisler
            {
                Tarih= DateOnly.FromDateTime(DateTime.Now),
                Durum=1,
                Musteriid= misafirid
            };
            _db.Siparislers.Add(siparisekle);
            _db.SaveChanges();
            int yeniSiparisId = siparisekle.Id;

            string sepet = HttpContext.Session.GetString("Sepet") ?? "";
            var urunler = sepet.Split(';', StringSplitOptions.RemoveEmptyEntries);
            decimal toplamfiyat =0;
            foreach (var s in urunler)
            {
                var p = s.Split('|');
                if (p.Length == 4)
                {
                    int urunId = int.Parse(p[0]);
                    int adet = int.Parse(p[1]);
                    string renk = p[2];
                    string beden = p[3].Replace("-btn", "");
                   
                }
               
                
                var siparisdetay = new SiparisDetay
                {
                    Siparisid = yeniSiparisId,
                    Urunid = int.Parse(s.Split('|')[0]),
                    Adet = int.Parse(s.Split('|')[1]),
                    Renk = s.Split('|')[2],
                    Beden = s.Split('|')[3].Replace("-btn", ""),
                    Fiyat = int.Parse(s.Split('|')[1]) * (_db.Urunlers.Find(int.Parse(s.Split('|')[0])).IndirimliFiyat ?? _db.Urunlers.Find(int.Parse(s.Split('|')[0])).Satis)

                };
                _db.SiparisDetays.Add(siparisdetay);
                _db.SaveChanges();
                var urunbilgi = int.Parse(s.Split('|')[0]);
                var adeti = _db.Urunlers.FirstOrDefault(x => x.Id == urunbilgi);
                adeti.Stok -= int.Parse(s.Split('|')[1]);
                _db.SaveChanges();
                toplamfiyat += (int.Parse(s.Split('|')[1]) * (_db.Urunlers.Find(int.Parse(s.Split('|')[0])).IndirimliFiyat ?? _db.Urunlers.Find(int.Parse(s.Split('|')[0])).Satis));


            }
            var siparistoplam = _db.Siparislers.Find(yeniSiparisId);
            siparistoplam.Toplam = toplamfiyat;
            _db.SaveChanges();
            HttpContext.Session.Remove("Sepet");
            return View();
        }
        public IActionResult Iptal()
        {

            return View();
        }
    }
}
