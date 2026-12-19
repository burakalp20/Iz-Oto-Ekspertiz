using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class EkspertizPaketi
{
    public int PaketId { get; set; }

    public string PaketAdi { get; set; } = null!;

    public string? Aciklama { get; set; }

    public decimal Fiyat { get; set; }

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();
}
