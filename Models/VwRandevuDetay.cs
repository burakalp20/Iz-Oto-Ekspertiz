using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class VwRandevuDetay
{
    public int RandevuId { get; set; }

    public string MusteriAdSoyad { get; set; } = null!;

    public string Plaka { get; set; } = null!;

    public string Marka { get; set; } = null!;

    public string Model { get; set; } = null!;

    public string PaketAdi { get; set; } = null!;

    public decimal Fiyat { get; set; }

    public string SubeAdi { get; set; } = null!;

    public DateOnly RandevuTarihi { get; set; }

    public TimeOnly RandevuSaati { get; set; }

    public string Durum { get; set; } = null!;
}
