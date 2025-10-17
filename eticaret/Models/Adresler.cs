using System;
using System.Collections.Generic;

namespace eticaret.Models;

public partial class Adresler
{
    public int Id { get; set; }

    public int? MisafirId { get; set; }

    public string Baslik { get; set; } = null!;

    public string AdSoyad { get; set; } = null!;

    public string? Email { get; set; }

    public string Telefon { get; set; } = null!;

    public string Il { get; set; } = null!;

    public string Ilce { get; set; } = null!;

    public string? Mahalle { get; set; }

    public string? PostaKodu { get; set; }

    public string AcikAdres { get; set; } = null!;

    public bool? Varsayilan { get; set; }

    public DateTime? OlusturmaTarihi { get; set; }

    public DateTime? GuncellemeTarihi { get; set; }

    public virtual Misafir? Misafir { get; set; }
}
