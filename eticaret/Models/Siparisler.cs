using System;
using System.Collections.Generic;

namespace eticaret.Models;

public partial class Siparisler
{
    public int Id { get; set; }

    public decimal? Toplam { get; set; }

    public DateOnly? Tarih { get; set; }

    public decimal? Indirim { get; set; }

    public int? Durum { get; set; }

    public string? Siparisnotu { get; set; }

    public int? Musteriid { get; set; }
}
