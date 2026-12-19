using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Sube
{
    public int SubeId { get; set; }

    public string SubeAdi { get; set; } = null!;

    public string Adres { get; set; } = null!;

    public string? Telefon { get; set; }

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();
}
