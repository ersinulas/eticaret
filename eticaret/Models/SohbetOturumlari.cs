using System;
using System.Collections.Generic;

namespace eticaret.Models;

public partial class SohbetOturumlari
{
    public int Id { get; set; }

    public int MusteriId { get; set; }

    public string OturumKodu { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public DateTime BaslangicTarihi { get; set; }

    public DateTime? BitisTarihi { get; set; }
}
