using System;
using System.Collections.Generic;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class Kullanici
{
    public int KullaniciId { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Sifre { get; set; } = null!;

    public string? Telefon { get; set; }

    public string Rol { get; set; } = null!;

    public virtual Musteri? Musteri { get; set; }

    public virtual Personel? Personel { get; set; }
}
