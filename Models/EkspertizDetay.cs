using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class EkspertizDetay
{
    public int DetayId { get; set; }

    public int SonucId { get; set; }

    public string KontrolAdi { get; set; } = null!;

    public string Durum { get; set; } = null!;

    public string? Aciklama { get; set; }

    public virtual EkspertizSonuc Sonuc { get; set; } = null!;
}
