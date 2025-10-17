using eticaret.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace eticaret.Controllers
{
    public class AdminSohbetController : Controller
    {
        private readonly EticaretContext _db;

        public AdminSohbetController(EticaretContext db)
        {
            _db = db;
        }

        // 🔹 Aktif sohbetleri listele
        public IActionResult Index()
        {
            var aktifOturumlar = _db.SohbetOturumlaris
                .Where(o => o.Durum == "Aktif")
                
                .OrderByDescending(o => o.BaslangicTarihi)
                .ToList();

            return View(aktifOturumlar);
        }

        // 🔹 Seçilen oturumu aç
        public IActionResult Detay(string oturumKodu)
        {
            var oturum = _db.SohbetOturumlaris.FirstOrDefault(o => o.OturumKodu == oturumKodu);
            if (oturum == null)
                return RedirectToAction("Index");

            var mesajlar = _db.SohbetMesajlaris
                .Where(m => m.OturumId == oturum.Id)
                .OrderBy(m => m.GonderimTarihi)
                .ToList();

            ViewBag.OturumKodu = oturum.OturumKodu;
            ViewBag.MusteriAdi = _db.Misafirs
                .Where(m => m.Id == oturum.MusteriId)
                .Select(m => m.Isim)
                .FirstOrDefault() ?? "Müşteri";

            return View(mesajlar);
        }

        // 🔹 Sohbeti kapat
        [HttpPost]
        public IActionResult Kapat(string oturumKodu)
        {
            var oturum = _db.SohbetOturumlaris.FirstOrDefault(o => o.OturumKodu == oturumKodu);
            if (oturum != null)
            {
                oturum.Durum = "Kapali";
                oturum.BitisTarihi = DateTime.Now;
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        public IActionResult Liste()
        {
            var aktifOturumlar = _db.SohbetOturumlaris
                .Where(o => o.Durum == "Aktif")
                .OrderByDescending(o => o.BaslangicTarihi)
                .ToList();

            return PartialView("_SohbetTablo", aktifOturumlar);
        }
    }
}
