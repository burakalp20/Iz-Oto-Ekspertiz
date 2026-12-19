using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Musteri
{
    public int MusteriId { get; set; }

    public int KullaniciId { get; set; }

    public virtual ICollection<Arac> Aracs { get; set; } = new List<Arac>();

    public virtual Kullanici Kullanici { get; set; } = null!;

    public virtual ICollection<Randevu> Randevus { get; set; } = new List<Randevu>();
}
