using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Arac
{
    public int AracId { get; set; }

    public int MusteriId { get; set; }

    public string Plaka { get; set; } = null!;

    public string Marka { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int? Yil { get; set; }

    public int? Kilometre { get; set; }

    public string? YakitTuru { get; set; }

    public virtual Musteri Musteri { get; set; } = null!;

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();
}
