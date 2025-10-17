using eticaret.Modeller;
using eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace eticaret.Controllers
{
    public class HomeController : Controller
    {
        private readonly EticaretContext _db;
        public HomeController(EticaretContext db)
        {
            _db = db;
           
        }


        public IActionResult Index()
        {

            var enCokSatanlar = _db.SiparisDetays
       .GroupBy(x => x.Urunid)
       .Select(g => new
       {
           UrunId = g.Key,
           ToplamAdet = g.Sum(x => x.Adet)
       })
       .OrderByDescending(x => x.ToplamAdet)
       .Take(5)
       .ToList();

            // Ürün bilgileriyle eþleþtiriyoruz
            var enCokSatanUrunler = enCokSatanlar
                .Select(x => new UrunSatisViewModel
                {
                    Urun = _db.Urunlers.FirstOrDefault(u => u.Id == x.UrunId),
                    ToplamSatis = x.ToplamAdet ?? 0
                })
                .Where(x => x.Urun != null)
                .ToList();

            // ViewModel’i oluþtur
            var urunler = new UrunListesi
            {
                Kategorilerim = _db.AnaKategoris.ToList(),
                Urunlerim = _db.Urunlers.ToList(),
                UrunGorsellerim = _db.UrunGorsels.ToList(),
                Altkategorilerim = _db.AltKategoris.ToList(),
                EnCokSatanUrunler = enCokSatanUrunler
            };

            return View(urunler);
        }
       

        [HttpGet]
        public IActionResult Shop(int? id, string? min, string? max)
        {
            var anaKategoriler = _db.AnaKategoris.ToList();
            var altKategoriler = _db.AltKategoris.ToList();
            var urunlerQuery = _db.Urunlers.AsQueryable();

            AnaKategori? seciliAnaKategori = null;
            List<AltKategori>? breadcrumbZincir = null;

            // --- Yardýmcý: Alt kategori torunlarýný topla ---
            List<int> GetAllSubCategoryIds(int parentId)
            {
                var result = new List<int>();
                var children = _db.AltKategoris
                                  .Where(x => x.AltkategoriId == parentId)
                                  .Select(x => x.Id)
                                  .ToList();

                foreach (var childId in children)
                {
                    result.Add(childId);
                    result.AddRange(GetAllSubCategoryIds(childId));
                }
                return result;
            }

            if (id.HasValue)
            {
                // 1) AltKategori mi?
                var alt = _db.AltKategoris.FirstOrDefault(x => x.Id == id);
                if (alt != null)
                {
                    // Kendisi + tüm torunlarý
                    var allIds = GetAllSubCategoryIds(alt.Id);
                    allIds.Add(alt.Id);
                    urunlerQuery = urunlerQuery.Where(u => allIds.Contains(u.Kategoriid));

                    // Breadcrumb oluþtur
                    breadcrumbZincir = new List<AltKategori>();
                    var current = alt;
                    while (current != null)
                    {
                        breadcrumbZincir.Add(current);
                        current = current.AltkategoriId != null
                                ? _db.AltKategoris.FirstOrDefault(x => x.Id == current.AltkategoriId)
                                : null;
                    }
                    breadcrumbZincir.Reverse();

                    // En üstteki ana kategori
                    if (current?.AnaKategoriId != null)
                        seciliAnaKategori = _db.AnaKategoris.FirstOrDefault(a => a.Id == current.AnaKategoriId);
                }
                else
                {
                    // 2) AnaKategori ise
                    seciliAnaKategori = _db.AnaKategoris.FirstOrDefault(a => a.Id == id);
                    if (seciliAnaKategori != null)
                    {
                        // Ana kategoriye baðlý tüm ilk seviye alt kategoriler
                        var firstLevel = _db.AltKategoris
                                            .Where(x => x.AnaKategoriId == seciliAnaKategori.Id)
                                            .Select(x => x.Id)
                                            .ToList();

                        var allIds = new List<int>();
                        foreach (var altId in firstLevel)
                        {
                            allIds.Add(altId);
                            allIds.AddRange(GetAllSubCategoryIds(altId));
                        }

                        urunlerQuery = urunlerQuery.Where(u => allIds.Contains(u.Kategoriid));
                    }
                }
            }

            // --- Fiyat filtresi ---
            if (!string.IsNullOrEmpty(min) && !string.IsNullOrEmpty(max))
            {
                decimal dMin = Convert.ToDecimal(min.TrimStart('$'));
                decimal dMax = Convert.ToDecimal(max.TrimStart('$'));
                urunlerQuery = urunlerQuery.Where(u => u.Satis >= dMin && u.Satis <= dMax);
            }

            // --- ViewModel ---
            var model = new UrunListesi
            {
                Kategorilerim = anaKategoriler,
                Altkategorilerim = altKategoriler,
                Urunlerim = urunlerQuery.ToList(),
                UrunGorsellerim = _db.UrunGorsels.ToList(),
                UrunDetaylarim = _db.UrunDetays.ToList(),
                SeciliAnaKategori = seciliAnaKategori,
                BreadcrumbZincir = breadcrumbZincir
            };

            return View(model);
        }
        [HttpGet]
        public IActionResult UrunDetay(int? urunid)
        {
            if (urunid == null)
                return RedirectToAction("Shop","Home");
            var urun = _db.Urunlers.FirstOrDefault(u => u.Id == urunid);
            var gorseller = _db.UrunGorsels.Where(g => g.Urunid == urunid).ToList();
            var detay = _db.UrunDetays.Where(d => d.Urunid == urunid).ToList();
            var model = new Malzeme
            {
                Urunlerim = new List<Urunler> { urun },
                UrunGorsellerim = gorseller,
                UrunDetaylarim = detay
            };
            return View(model);
        }



        public IActionResult Uye()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Uye(string isim, string mail,string sifre)
        {
            var dogrulamakodu = new Random().Next(1000, 9999).ToString();
            var misafir = new Misafir
            {
                Isim = isim,
                Mail = mail,
                Sifre = sifre,
                Kod = dogrulamakodu,
                Durum = false

            };
            _db.Misafirs.Add(misafir);
            _db.SaveChanges();
            try
            {
                var gonderen = "ersin.ulas62@gmail.com";         // kendi gmail adresiniz
                var sifreApp = "qcyl vvec cowk qjgj";            // Google App Password (16 haneli)

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(gonderen, sifreApp),
                    EnableSsl = true
                };

                var mesaj = new MailMessage();
                mesaj.From = new MailAddress(gonderen, "E ticaret");
                mesaj.To.Add(mail);
                mesaj.Subject = "Doðrulama Kodu";
                mesaj.Body = $"Merhaba {isim}, doðrulama kodunuz: {dogrulamakodu}";
                smtp.Send(mesaj);
            }
            catch (Exception ex)
            {
                // hata logu için
                Console.WriteLine(ex.Message);
            }

            return RedirectToAction("Dogrula", "Home");

        }
        [HttpGet]
        public IActionResult Dogrula()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Dogrula( string kod)
        {
            var onay= _db.Misafirs.FirstOrDefault(m => m.Kod == kod);
            if (onay != null)
            {
                onay.Durum = true;
                _db.SaveChanges();
                HttpContext.Session.SetInt32("UserId", onay.Id);
                HttpContext.Session.SetString("Username", onay.Isim);
                
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Giris(string mail, string sifre)
        {
            var uye = _db.Misafirs.FirstOrDefault(m => m.Mail == mail && m.Sifre == sifre && m.Durum==true);
            if (uye != null)
            {
                HttpContext.Session.SetInt32("UserId", uye.Id);
                HttpContext.Session.SetString("Username", uye.Isim);
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Hata = "Mail veya þifre hatalý ya da üye doðrulamasý yapýlmamýþ.";
            return RedirectToAction("Uye", "Home");
            
        }
        [HttpGet]
        public IActionResult Cikis()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Iletisim()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
      

    }
}
