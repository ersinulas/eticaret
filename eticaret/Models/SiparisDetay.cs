using System;
using System.Collections.Generic;

namespace eticaret.Models;

public partial class SiparisDetay
{
    public int Id { get; set; }

    public int? Urunid { get; set; }

    public decimal? Fiyat { get; set; }

    public int? Adet { get; set; }

    public string? Renk { get; set; }

    public string? Beden { get; set; }

    public int? Siparisid { get; set; }
}
