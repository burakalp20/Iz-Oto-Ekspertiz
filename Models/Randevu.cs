using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Randevu
{
    public int RandevuId { get; set; }

    public int MusteriId { get; set; }

    public int AracId { get; set; }

    public int PaketId { get; set; }

    public int SubeId { get; set; }

    public DateOnly RandevuTarihi { get; set; }

    public TimeOnly RandevuSaati { get; set; }

    public string Durum { get; set; } = null!;

    public virtual Arac Arac { get; set; } = null!;

    public virtual EkspertizSonuc? EkspertizSonuc { get; set; }

    public virtual Musteri Musteri { get; set; } = null!;

    public virtual Odeme? Odeme { get; set; }

    public virtual EkspertizPaketi Paket { get; set; } = null!;

    public virtual Sube Sube { get; set; } = null!;
}
