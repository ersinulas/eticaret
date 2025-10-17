using System;
using System.Collections.Generic;

namespace eticaret.Models;

public partial class SohbetMesajlari
{
    public int Id { get; set; }

    public int OturumId { get; set; }

    public string GonderenTuru { get; set; } = null!;

    public string GonderenAdi { get; set; } = null!;

    public string Mesaj { get; set; } = null!;

    public DateTime GonderimTarihi { get; set; }
}
