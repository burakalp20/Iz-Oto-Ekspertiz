using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class EkspertizSonuc
{
    public int SonucId { get; set; }

    public int RandevuId { get; set; }

    public int PersonelId { get; set; }

    public string GenelDurum { get; set; } = null!;

    public string? Aciklama { get; set; }

    public DateOnly SonucTarihi { get; set; }

    public virtual ICollection<EkspertizDetay> EkspertizDetays { get; set; } = new List<EkspertizDetay>();

    public virtual Personel Personel { get; set; } = null!;

    public virtual Randevu Randevu { get; set; } = null!;
}
