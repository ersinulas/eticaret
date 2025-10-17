using eticaret.Models;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using System.Threading.Tasks;

namespace eticaret.Hubs
{
    public class SohbetHub : Hub
    {
        private readonly EticaretContext _db;

        public SohbetHub(EticaretContext db)
        {
            _db = db;
        }

        
        public async Task OturumaKatil(string oturumKodu)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, oturumKodu);
        }

       
        public async Task MesajGonder(string oturumKodu, string gonderenTuru, string gonderenAdi, string mesaj)
        {
            // 1️⃣ İlgili oturumu bul
            var oturum = _db.SohbetOturumlaris.FirstOrDefault(o => o.OturumKodu == oturumKodu);
            if (oturum == null)
                return;

            // 2️⃣ Mesajı veritabanına kaydet
            var yeniMesaj = new SohbetMesajlari
            {
                OturumId = oturum.Id,
                GonderenTuru = gonderenTuru,
                GonderenAdi = gonderenAdi,
                Mesaj = mesaj,
                GonderimTarihi = DateTime.Now
            };

            _db.SohbetMesajlaris.Add(yeniMesaj);
            await _db.SaveChangesAsync(); // ✅ async olarak kaydediyoruz

            // 3️⃣ Aynı oturum grubundaki herkese gönder
            await Clients.Group(oturumKodu)
                .SendAsync("MesajAl", gonderenTuru, gonderenAdi, mesaj, yeniMesaj.GonderimTarihi);
        }
    }
}
