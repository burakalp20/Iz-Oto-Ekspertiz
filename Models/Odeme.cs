using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Odeme
{
    public int OdemeId { get; set; }

    public int RandevuId { get; set; }

    public decimal Tutar { get; set; }

    public DateOnly? OdemeTarihi { get; set; }

    public string OdemeDurumu { get; set; } = null!;

    public virtual Randevu Randevu { get; set; } = null!;
}
