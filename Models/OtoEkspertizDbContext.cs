using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OtoEkspertizRandevuSistemi.Models;

public partial class OtoEkspertizDbContext : DbContext
{
    public OtoEkspertizDbContext()
    {
    }

    public OtoEkspertizDbContext(DbContextOptions<OtoEkspertizDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Arac> Aracs { get; set; }

    public virtual DbSet<EkspertizDetay> EkspertizDetays { get; set; }

    public virtual DbSet<EkspertizPaketi> EkspertizPaketis { get; set; }

    public virtual DbSet<EkspertizSonuc> EkspertizSonucs { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<Musteri> Musteris { get; set; }

    public virtual DbSet<Odeme> Odemes { get; set; }

    public virtual DbSet<Personel> Personels { get; set; }

    public virtual DbSet<Randevu> Randevus { get; set; }

    public virtual DbSet<Sube> Subes { get; set; }

    public virtual DbSet<VwRandevuDetay> VwRandevuDetays { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Arac>(entity =>
        {
            entity.HasKey(e => e.AracId).HasName("PK__Arac__BE5EE87A3411EF5D");

            entity.ToTable("Arac");

            entity.HasIndex(e => e.Plaka, "IX_Arac_Plaka");

            entity.HasIndex(e => e.Plaka, "UQ__Arac__0C052B2F774CE5F7").IsUnique();

            entity.Property(e => e.AracId).HasColumnName("arac_id");
            entity.Property(e => e.Kilometre).HasColumnName("kilometre");
            entity.Property(e => e.Marka)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("marka");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("model");
            entity.Property(e => e.MusteriId).HasColumnName("musteri_id");
            entity.Property(e => e.Plaka)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("plaka");
            entity.Property(e => e.YakitTuru)
                .HasMaxLength(30)
                .IsUnicode(true)
                .HasColumnName("yakit_turu");
            entity.Property(e => e.Yil).HasColumnName("yil");

            entity.HasOne(d => d.Musteri).WithMany(p => p.Aracs)
                .HasForeignKey(d => d.MusteriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Arac_Musteri");
        });

        modelBuilder.Entity<EkspertizDetay>(entity =>
        {
            entity.HasKey(e => e.DetayId).HasName("PK__Eksperti__92D9F0D4E3CAA3C5");

            entity.ToTable("EkspertizDetay");

            entity.Property(e => e.DetayId).HasColumnName("detay_id");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(255)
                .IsUnicode(true)
                .HasColumnName("aciklama");
            entity.Property(e => e.Durum)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("durum");
            entity.Property(e => e.KontrolAdi)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("kontrol_adi");
            entity.Property(e => e.SonucId).HasColumnName("sonuc_id");

            entity.HasOne(d => d.Sonuc).WithMany(p => p.EkspertizDetays)
                .HasForeignKey(d => d.SonucId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EkspertizDetay_Sonuc");
        });

        modelBuilder.Entity<EkspertizPaketi>(entity =>
        {
            entity.HasKey(e => e.PaketId).HasName("PK__Eksperti__B2326EF417F65C63");

            entity.ToTable("EkspertizPaketi");

            entity.Property(e => e.PaketId).HasColumnName("paket_id");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(255)
                .IsUnicode(true)
                .HasColumnName("aciklama");
            entity.Property(e => e.Fiyat)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("fiyat");
            entity.Property(e => e.PaketAdi)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("paket_adi");
        });

        modelBuilder.Entity<EkspertizSonuc>(entity =>
        {
            entity.HasKey(e => e.SonucId).HasName("PK__Eksperti__0504D06311E91504");

            entity.ToTable("EkspertizSonuc");

            entity.HasIndex(e => e.RandevuId, "IX_EkspertizSonuc_Randevu");

            entity.HasIndex(e => e.RandevuId, "UQ__Eksperti__98699B2861AE24FF").IsUnique();

            entity.Property(e => e.SonucId).HasColumnName("sonuc_id");
            entity.Property(e => e.Aciklama)
                .HasColumnType("nvarchar(max)")
                .HasColumnName("aciklama");
            entity.Property(e => e.GenelDurum)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("genel_durum");
            entity.Property(e => e.PersonelId).HasColumnName("personel_id");
            entity.Property(e => e.RandevuId).HasColumnName("randevu_id");
            entity.Property(e => e.SonucTarihi).HasColumnName("sonuc_tarihi");

            entity.HasOne(d => d.Personel).WithMany(p => p.EkspertizSonucs)
                .HasForeignKey(d => d.PersonelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EkspertizSonuc_Personel");

            entity.HasOne(d => d.Randevu).WithOne(p => p.EkspertizSonuc)
                .HasForeignKey<EkspertizSonuc>(d => d.RandevuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EkspertizSonuc_Randevu");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.HasKey(e => e.KullaniciId).HasName("PK__Kullanic__9F0EC30235B090A7");

            entity.ToTable("Kullanici");

            entity.HasIndex(e => e.Email, "IX_Kullanici_Email");

            entity.HasIndex(e => e.Email, "UQ__Kullanic__AB6E61649C7025FD").IsUnique();

            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("ad");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("email");
            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("rol");
            entity.Property(e => e.Sifre)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("sifre");
            entity.Property(e => e.Soyad)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("soyad");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("telefon");
        });

        modelBuilder.Entity<Musteri>(entity =>
        {
            entity.HasKey(e => e.MusteriId).HasName("PK__Musteri__966D46E299D601C8");

            entity.ToTable("Musteri");

            entity.HasIndex(e => e.KullaniciId, "UQ__Musteri__9F0EC303B5EA4280").IsUnique();

            entity.Property(e => e.MusteriId).HasColumnName("musteri_id");
            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Musteri)
                .HasForeignKey<Musteri>(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musteri_Kullanici");
        });

        modelBuilder.Entity<Odeme>(entity =>
        {
            entity.HasKey(e => e.OdemeId).HasName("PK__Odeme__3074695987D7BD77");

            entity.ToTable("Odeme");

            entity.HasIndex(e => e.RandevuId, "UQ__Odeme__98699B2868826C06").IsUnique();

            entity.Property(e => e.OdemeId).HasColumnName("odeme_id");
            entity.Property(e => e.OdemeDurumu)
                .HasMaxLength(30)
                .IsUnicode(true)
                .HasDefaultValue("Beklemede")
                .HasColumnName("odeme_durumu");
            entity.Property(e => e.OdemeTarihi).HasColumnName("odeme_tarihi");
            entity.Property(e => e.RandevuId).HasColumnName("randevu_id");
            entity.Property(e => e.Tutar)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("tutar");

            entity.HasOne(d => d.Randevu).WithOne(p => p.Odeme)
                .HasForeignKey<Odeme>(d => d.RandevuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Odeme_Randevu");
        });

        modelBuilder.Entity<Personel>(entity =>
        {
            entity.HasKey(e => e.PersonelId).HasName("PK__Personel__48A5539F36C76082");

            entity.ToTable("Personel");

            entity.HasIndex(e => e.KullaniciId, "UQ__Personel__9F0EC3038B4F2105").IsUnique();

            entity.Property(e => e.PersonelId).HasColumnName("personel_id");
            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.Uzmanlik)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("uzmanlik");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Personel)
                .HasForeignKey<Personel>(d => d.KullaniciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Personel_Kullanici");
        });

        modelBuilder.Entity<Randevu>(entity =>
        {
            entity.HasKey(e => e.RandevuId).HasName("PK__Randevu__98699B29EC6BEE38");

            entity.ToTable("Randevu", tb => tb.HasTrigger("TR_Randevu_Tamamlandi_OdemeGuncelle"));

            entity.HasIndex(e => e.MusteriId, "IX_Randevu_Musteri");

            entity.HasIndex(e => new { e.RandevuTarihi, e.RandevuSaati }, "IX_Randevu_TarihSaat");

            entity.Property(e => e.RandevuId).HasColumnName("randevu_id");
            entity.Property(e => e.AracId).HasColumnName("arac_id");
            entity.Property(e => e.Durum)
                .HasMaxLength(30)
                .IsUnicode(true)
                .HasDefaultValue("Beklemede")
                .HasColumnName("durum");
            entity.Property(e => e.MusteriId).HasColumnName("musteri_id");
            entity.Property(e => e.PaketId).HasColumnName("paket_id");
            entity.Property(e => e.RandevuSaati).HasColumnName("randevu_saati");
            entity.Property(e => e.RandevuTarihi).HasColumnName("randevu_tarihi");
            entity.Property(e => e.SubeId).HasColumnName("sube_id");

            entity.HasOne(d => d.Arac).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.AracId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Randevu_Arac");

            entity.HasOne(d => d.Musteri).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.MusteriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Randevu_Musteri");

            entity.HasOne(d => d.Paket).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.PaketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Randevu_Paket");

            entity.HasOne(d => d.Sube).WithMany(p => p.Randevus)
                .HasForeignKey(d => d.SubeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Randevu_Sube");
        });

        modelBuilder.Entity<Sube>(entity =>
        {
            entity.HasKey(e => e.SubeId).HasName("PK__Sube__64674BC3B46A451D");

            entity.ToTable("Sube");

            entity.Property(e => e.SubeId).HasColumnName("sube_id");
            entity.Property(e => e.Adres)
                .HasMaxLength(255)
                .IsUnicode(true)
                .HasColumnName("adres");
            entity.Property(e => e.SubeAdi)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("sube_adi");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("telefon");
        });

        modelBuilder.Entity<VwRandevuDetay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_Randevu_Detay");

            entity.Property(e => e.Durum)
                .HasMaxLength(30)
                .IsUnicode(true)
                .HasColumnName("durum");
            entity.Property(e => e.Fiyat)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("fiyat");
            entity.Property(e => e.Marka)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("marka");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(true)
                .HasColumnName("model");
            entity.Property(e => e.MusteriAdSoyad)
                .HasMaxLength(101)
                .IsUnicode(true)
                .HasColumnName("musteri_ad_soyad");
            entity.Property(e => e.PaketAdi)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("paket_adi");
            entity.Property(e => e.Plaka)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("plaka");
            entity.Property(e => e.RandevuId).HasColumnName("randevu_id");
            entity.Property(e => e.RandevuSaati).HasColumnName("randevu_saati");
            entity.Property(e => e.RandevuTarihi).HasColumnName("randevu_tarihi");
            entity.Property(e => e.SubeAdi)
                .HasMaxLength(100)
                .IsUnicode(true)
                .HasColumnName("sube_adi");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}


