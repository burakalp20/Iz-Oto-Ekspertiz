using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Personel
{
    public int PersonelId { get; set; }

    public int KullaniciId { get; set; }

    public string? Uzmanlik { get; set; }

    public virtual ICollection<EkspertizSonuc> EkspertizSonucs { get; set; } = new List<EkspertizSonuc>();

    public virtual Kullanici Kullanici { get; set; } = null!;
}
