using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using eticaret.Models;
using eticaret.Modeller;

namespace eticaret.Controllers
{
    public class Admin : Controller
    {
        private readonly EticaretContext _db;
        private readonly IWebHostEnvironment _env;

        public Admin(EticaretContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Giris", "Admin");
            var bugun = DateOnly.FromDateTime(DateTime.Now);
            var bilgiler = new AdminVeri
            {
                KullaniciSayisi = _db.Misafirs.Count(),
                GunlukSatis = _db.Siparislers.Where(c => c.Tarih == bugun).Count(),
                ToplamKazanc = _db.Siparislers.Where(d=>d.Durum==1||d.Durum==2||d.Durum==3).Sum(x => x.Toplam) ?? 0m,
                SiparisListesi = _db.Siparislers.OrderByDescending(x => x.Id).Take(10).ToList()
            };
            return View(bilgiler);
        }
        public IActionResult Siparisler()
        {
            var siparisler = _db.Siparislers
        .OrderByDescending(x => x.Tarih)
        .ToList();

            return View(siparisler); 
        }
        public IActionResult SiparisDetay(int id)
        {

            var siparis = _db.Siparislers.Find(id); // sipariş bilgisi
            var siparisDetaylar = _db.SiparisDetays
                .Where(x => x.Siparisid == id)
                .ToList();

            ViewBag.Siparis = siparis;
            return View(siparisDetaylar);
        }
        [HttpPost]
        public IActionResult DurumGuncelle(int siparisId, int durum)
        {
            var siparis = _db.Siparislers.Find(siparisId);
            if (siparis != null)
            {
                siparis.Durum = durum;
                _db.SaveChanges();
            }

            // Güncelleme sonrası aynı sayfaya geri dön
            return RedirectToAction("SiparisDetay", new { id = siparisId });
        }

        [HttpGet]
        public IActionResult Giris() => View();

        [HttpPost]
        public IActionResult Giris(string username, string password)
        {
            var dogrula = _db.Kullanicis.FirstOrDefault(x => x.Username == username && x.Password == password);
            if (dogrula != null)
            {
                if (dogrula.Durum == false)
                {
                    ViewBag.ErrorMessage = "Kullanıcı hesabınız devre dışı bırakılmış.";
                    return View();
                }
                HttpContext.Session.SetInt32("UserId", dogrula.Id);
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Index", "Admin");
            }
            ViewBag.ErrorMessage = "Kullanıcı adı veya şifre yanlış.";
            return View();
        }
        [HttpGet]
        public IActionResult Urunler()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Giris", "Admin");

            var urunler = (from u in _db.Urunlers
                           join k in _db.AltKategoris on u.Kategoriid equals k.Id
                           select new UrunListeViewModel
                           {
                               Id = u.Id,
                               UrunAdi = u.UrunAdi,
                               KategoriAdi = k.KategoriAdi,
                               Alis = u.Alis,
                               Satis = u.Satis,
                               IndirimliFiyat = u.IndirimliFiyat,
                               Stok = u.Stok,
                               Aciklama = u.Aciklama
                           }).ToList();


            return View(urunler); // => List<UrunListeViewModel>
        }



        [HttpGet]
        public IActionResult UrunEkle()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Giris", "Admin");

            var veriler = new UrunKayit
            {
                Vergiler = _db.Vergis.ToList(),
                Kategorilerim = _db.AnaKategoris.ToList()
            };
            return View(veriler);
        }

        // ========== YENİ: ÜRÜN EKLE [POST] ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UrunEkle(string UrunAdi,int Stok,string? Aciklama,string? Alis,string? Satis,string? Indirimli,int Kategori,int Vergi,List<IFormFile>? Gorseller)
        {
            // Basit doğrulama
            if (string.IsNullOrWhiteSpace(UrunAdi) || Kategori <= 0)
            {
              
                var veriler = new UrunKayit
                {
                    Vergiler = _db.Vergis.ToList(),
                    Kategorilerim = _db.AnaKategoris.ToList()
                };
                return View(veriler);
            }

            decimal? ParseDec(string? s)
            {
                if (string.IsNullOrWhiteSpace(s)) return null;
                var styles = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;
                // TR
                if (decimal.TryParse(s, styles, new CultureInfo("tr-TR"), out var tr)) return tr;
                // Invariant
                if (decimal.TryParse(s, styles, CultureInfo.InvariantCulture, out var inv)) return inv;
                // Son çare
                s = s.Replace(",", ".");
                if (decimal.TryParse(s, styles, CultureInfo.InvariantCulture, out var inv2)) return inv2;
                return null;
            }

            var urun = new Urunler
            {
                UrunAdi = UrunAdi.Trim(),
                Stok = Stok,
                Kategoriid = Kategori,
                Alis = ParseDec(Alis),
                Satis = ParseDec(Satis) ?? 0,
                Vergiid = Vergi,
                IndirimliFiyat = ParseDec(Indirimli),
                Aciklama = Aciklama
            };

            _db.Urunlers.Add(urun);
            await _db.SaveChangesAsync(); // urun.Id oluştu

            // Çoklu görsel kaydı
            if (Gorseller != null && Gorseller.Count > 0)
            {
                var root = Path.Combine(_env.WebRootPath, "uploads", "urunler", urun.Id.ToString());
                Directory.CreateDirectory(root);

                var kayitlar = new List<UrunGorsel>();
                int i = 0;

                foreach (var file in Gorseller.Where(f => f != null && f.Length > 0))
                {
                    var ext = Path.GetExtension(file.FileName);
                    var fileName = $"{Guid.NewGuid():N}{ext}";
                    var full = Path.Combine(root, fileName);

                    using (var fs = System.IO.File.Create(full))
                        await file.CopyToAsync(fs);

                    var relativeUrl = $"/uploads/urunler/{urun.Id}/{fileName}";
                    kayitlar.Add(new UrunGorsel
                    {
                        Urunid = urun.Id,
                        Ad = relativeUrl,
                        Baslangic = (i == 0)
                    });
                    i++;
                }

                _db.UrunGorsels.AddRange(kayitlar);
                await _db.SaveChangesAsync();
            }

            // Detay giriş sayfasına
            return RedirectToAction(nameof(UrunDetay), new { id = urun.Id });
        }

        // ========== YENİ: ÜRÜN DETAY ==========
        [HttpGet]
        public IActionResult UrunDetay(int id)
        {
            var urun = _db.Urunlers.Find(id);
            if (urun == null) return NotFound();

            var detaylar = _db.UrunDetays
                              .Where(x => x.Urunid == id)
                              .OrderBy(x => x.Id)
                              .ToList();

            var vm = new UrunDetayView
            {
                UrunId = id,
                UrunAdi = urun.UrunAdi,
                Detaylar = detaylar
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UrunDetayEkle(
            int UrunId,
            List<int?>? Numara,
            List<string?>? Beden,
            List<string?>? Renk,
            List<string?>? Boy
        )
        {
            if (UrunId <= 0) return BadRequest();

            int rowCount = new[] {
                Numara?.Count ?? 0,
                Beden?.Count ?? 0,
                Renk?.Count ?? 0,
                Boy?.Count ?? 0
            }.Max();

            var eklenecek = new List<UrunDetay>();

            for (int i = 0; i < rowCount; i++)
            {
                int? numara = (Numara != null && i < Numara.Count) ? Numara[i] : null;
                string? beden = (Beden != null && i < Beden.Count) ? Beden[i] : null;
                string? renk = (Renk != null && i < Renk.Count) ? Renk[i] : null;
                string? boy = (Boy != null && i < Boy.Count) ? Boy[i] : null;

                bool bos = numara == null &&
                           string.IsNullOrWhiteSpace(beden) &&
                           string.IsNullOrWhiteSpace(renk) &&
                           string.IsNullOrWhiteSpace(boy);

                if (bos) continue;

                eklenecek.Add(new UrunDetay
                {
                    Urunid = UrunId,
                    Numara = numara,
                    Beden = string.IsNullOrWhiteSpace(beden) ? null : beden.Trim(),
                    Renk = string.IsNullOrWhiteSpace(renk) ? null : renk.Trim(),
                    Boy = string.IsNullOrWhiteSpace(boy) ? null : boy.Trim(),
                });
            }

            if (eklenecek.Count > 0)
            {
                _db.UrunDetays.AddRange(eklenecek);
                _db.SaveChanges();
            }

            return RedirectToAction(nameof(UrunDetay), new { id = UrunId });
        }

        // ---- Kategori zinciri mevcut metotlarınız (aynen bırakıyoruz) ----
        [HttpGet]
        public IActionResult KategoriGetir(int id)
        {
            var gelen = _db.AltKategoris
                .Where(x => x.AnaKategoriId == id && x.AltkategoriId == null)
                .OrderBy(x => x.KategoriAdi)
                .ToList();

            if (gelen.Count == 0)
                return Content(string.Empty, "text/html");

            var sb = new System.Text.StringBuilder();
            sb.Append("<select class='form-select form-select-lg kategori-select'>");
            sb.Append("<option value=''>Seçim Yapınız</option>");
            foreach (var item in gelen)
                sb.Append($"<option value='{item.Id}'>{item.KategoriAdi}</option>");
            sb.Append("</select>");
            return Content(sb.ToString(), "text/html");
        }

        [HttpGet]
        public IActionResult AltKategoriGetir(int id)
        {
            var gelen = _db.AltKategoris
                .Where(x => x.AltkategoriId == id)
                .OrderBy(x => x.KategoriAdi)
                .ToList();

            if (gelen.Count == 0) return Content(string.Empty, "text/html");

            var sb = new System.Text.StringBuilder();
            sb.Append("<select class='form-select form-select-lg kategori-select'>");
            sb.Append("<option value=''>Seçim Yapınız</option>");
            foreach (var item in gelen)
                sb.Append($"<option value='{item.Id}'>{item.KategoriAdi}</option>");
            sb.Append("</select>");
            return Content(sb.ToString(), "text/html");
        }

        [HttpGet]
        public IActionResult Kategoriler()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Giris", "Admin");

            var anaktg = _db.AnaKategoris.ToList();
            var altktg = _db.AltKategoris.ToList();
            var ktg = new Kategori
            {
                AnaKategoriList = anaktg,
                AltKategoriList = altktg
            };
            return View(ktg);
        }

        [HttpPost]
        public IActionResult KategoriEkle(string Kategori_Adi, string? AltKategori, string AnaKategori)
        {
            if (AnaKategori == "0")
            {
                var ktgekle = new AnaKategori { KategoriAdi = Kategori_Adi };
                _db.AnaKategoris.Add(ktgekle);
                _db.SaveChanges();
                ViewBag.Hata = "Kategori Ekleme İşleminiz Tamamlanmıştır ";
            }
            else
            {
                int anaktgid = Convert.ToInt32(AnaKategori);
                if (AltKategori == "0")
                {
                    var altktg = new AltKategori
                    {
                        AnaKategoriId = anaktgid,
                        KategoriAdi = Kategori_Adi,
                        Durum = true,
                        AltkategoriId = null
                    };
                    _db.AltKategoris.Add(altktg);
                }
                else
                {
                    int altktgid = Convert.ToInt32(AltKategori);
                    var altktg = new AltKategori
                    {
                        AnaKategoriId = anaktgid,
                        KategoriAdi = Kategori_Adi,
                        Durum = true,
                        AltkategoriId = altktgid
                    };
                    _db.AltKategoris.Add(altktg);
                }
                _db.SaveChanges();
            }
            return RedirectToAction("Kategoriler", "Admin");
        }
    }

    // Basit bir ViewModel: Ürün Detay sayfası için
    public class UrunDetayView
    {
        public int UrunId { get; set; }
        public string UrunAdi { get; set; } = "";
        public List<UrunDetay> Detaylar { get; set; } = new();
    }
}
