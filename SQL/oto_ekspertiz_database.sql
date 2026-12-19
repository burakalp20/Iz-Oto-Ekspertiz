-- Yalnızca yeni ve boş kurulum için. Uygulama tabloları kendisi de oluşturabilir.
CREATE DATABASE [OtoEkspertizDB] COLLATE Turkish_100_CI_AS
GO
USE [OtoEkspertizDB]
GO
/****** Nesnesi: Table [dbo].[Kullanici] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kullanici](
	[kullanici_id] [int] IDENTITY(1,1) NOT NULL,
	[ad] [nvarchar](50) NOT NULL,
	[soyad] [nvarchar](50) NOT NULL,
	[email] [nvarchar](100) NOT NULL,
	[sifre] [nvarchar](100) NOT NULL,
	[telefon] [nvarchar](20) NULL,
	[rol] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[kullanici_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Musteri] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Musteri](
	[musteri_id] [int] IDENTITY(1,1) NOT NULL,
	[kullanici_id] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[musteri_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Sube] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sube](
	[sube_id] [int] IDENTITY(1,1) NOT NULL,
	[sube_adi] [nvarchar](100) NOT NULL,
	[adres] [nvarchar](255) NOT NULL,
	[telefon] [nvarchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[sube_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Arac] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Arac](
	[arac_id] [int] IDENTITY(1,1) NOT NULL,
	[musteri_id] [int] NOT NULL,
	[plaka] [nvarchar](20) NOT NULL,
	[marka] [nvarchar](50) NOT NULL,
	[model] [nvarchar](50) NOT NULL,
	[yil] [int] NULL,
	[kilometre] [int] NULL,
	[yakit_turu] [nvarchar](30) NULL,
PRIMARY KEY CLUSTERED 
(
	[arac_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[EkspertizPaketi] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EkspertizPaketi](
	[paket_id] [int] IDENTITY(1,1) NOT NULL,
	[paket_adi] [nvarchar](100) NOT NULL,
	[aciklama] [nvarchar](255) NULL,
	[fiyat] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[paket_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Randevu] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Randevu](
	[randevu_id] [int] IDENTITY(1,1) NOT NULL,
	[musteri_id] [int] NOT NULL,
	[arac_id] [int] NOT NULL,
	[paket_id] [int] NOT NULL,
	[sube_id] [int] NOT NULL,
	[randevu_tarihi] [date] NOT NULL,
	[randevu_saati] [time](7) NOT NULL,
	[durum] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[randevu_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: View [dbo].[VW_Randevu_Detay] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[VW_Randevu_Detay]
AS
SELECT 
    r.randevu_id,
    k.ad + ' ' + k.soyad AS musteri_ad_soyad,
    a.plaka,
    a.marka,
    a.model,
    ep.paket_adi,
    ep.fiyat,
    s.sube_adi,
    r.randevu_tarihi,
    r.randevu_saati,
    r.durum
FROM Randevu r
INNER JOIN Musteri m ON r.musteri_id = m.musteri_id
INNER JOIN Kullanici k ON m.kullanici_id = k.kullanici_id
INNER JOIN Arac a ON r.arac_id = a.arac_id
INNER JOIN EkspertizPaketi ep ON r.paket_id = ep.paket_id
INNER JOIN Sube s ON r.sube_id = s.sube_id;
GO
/****** Nesnesi: Table [dbo].[EkspertizDetay] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EkspertizDetay](
	[detay_id] [int] IDENTITY(1,1) NOT NULL,
	[sonuc_id] [int] NOT NULL,
	[kontrol_adi] [nvarchar](100) NOT NULL,
	[durum] [nvarchar](50) NOT NULL,
	[aciklama] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[detay_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[EkspertizSonuc] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EkspertizSonuc](
	[sonuc_id] [int] IDENTITY(1,1) NOT NULL,
	[randevu_id] [int] NOT NULL,
	[personel_id] [int] NOT NULL,
	[genel_durum] [nvarchar](50) NOT NULL,
	[aciklama] [nvarchar](max) NULL,
	[sonuc_tarihi] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[sonuc_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Odeme] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Odeme](
	[odeme_id] [int] IDENTITY(1,1) NOT NULL,
	[randevu_id] [int] NOT NULL,
	[tutar] [decimal](10, 2) NOT NULL,
	[odeme_tarihi] [date] NULL,
	[odeme_durumu] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[odeme_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Nesnesi: Table [dbo].[Personel] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Personel](
	[personel_id] [int] IDENTITY(1,1) NOT NULL,
	[kullanici_id] [int] NOT NULL,
	[uzmanlik] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[personel_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

GO
SET ANSI_PADDING ON
GO
/****** Nesnesi: Index [UQ__Arac__0C052B2F774CE5F7] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[Arac] ADD UNIQUE NONCLUSTERED 
(
	[plaka] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Nesnesi: Index [IX_Arac_Plaka] Betik Tarihi: 29.06.2026 15:01:18 ******/
CREATE NONCLUSTERED INDEX [IX_Arac_Plaka] ON [dbo].[Arac]
(
	[plaka] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [UQ__Eksperti__98699B2861AE24FF] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[EkspertizSonuc] ADD UNIQUE NONCLUSTERED 
(
	[randevu_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [IX_EkspertizSonuc_Randevu] Betik Tarihi: 29.06.2026 15:01:18 ******/
CREATE NONCLUSTERED INDEX [IX_EkspertizSonuc_Randevu] ON [dbo].[EkspertizSonuc]
(
	[randevu_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Nesnesi: Index [UQ__Kullanic__AB6E61649C7025FD] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[Kullanici] ADD UNIQUE NONCLUSTERED 
(
	[email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Nesnesi: Index [IX_Kullanici_Email] Betik Tarihi: 29.06.2026 15:01:18 ******/
CREATE NONCLUSTERED INDEX [IX_Kullanici_Email] ON [dbo].[Kullanici]
(
	[email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [UQ__Musteri__9F0EC303B5EA4280] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[Musteri] ADD UNIQUE NONCLUSTERED 
(
	[kullanici_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [UQ__Odeme__98699B2868826C06] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[Odeme] ADD UNIQUE NONCLUSTERED 
(
	[randevu_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [UQ__Personel__9F0EC3038B4F2105] Betik Tarihi: 29.06.2026 15:01:18 ******/
ALTER TABLE [dbo].[Personel] ADD UNIQUE NONCLUSTERED 
(
	[kullanici_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [IX_Randevu_Musteri] Betik Tarihi: 29.06.2026 15:01:18 ******/
CREATE NONCLUSTERED INDEX [IX_Randevu_Musteri] ON [dbo].[Randevu]
(
	[musteri_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Nesnesi: Index [IX_Randevu_TarihSaat] Betik Tarihi: 29.06.2026 15:01:18 ******/
CREATE NONCLUSTERED INDEX [IX_Randevu_TarihSaat] ON [dbo].[Randevu]
(
	[randevu_tarihi] ASC,
	[randevu_saati] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Odeme] ADD  DEFAULT ('Beklemede') FOR [odeme_durumu]
GO
ALTER TABLE [dbo].[Randevu] ADD  DEFAULT ('Beklemede') FOR [durum]
GO
ALTER TABLE [dbo].[Arac]  WITH CHECK ADD  CONSTRAINT [FK_Arac_Musteri] FOREIGN KEY([musteri_id])
REFERENCES [dbo].[Musteri] ([musteri_id])
GO
ALTER TABLE [dbo].[Arac] CHECK CONSTRAINT [FK_Arac_Musteri]
GO
ALTER TABLE [dbo].[EkspertizDetay]  WITH CHECK ADD  CONSTRAINT [FK_EkspertizDetay_Sonuc] FOREIGN KEY([sonuc_id])
REFERENCES [dbo].[EkspertizSonuc] ([sonuc_id])
GO
ALTER TABLE [dbo].[EkspertizDetay] CHECK CONSTRAINT [FK_EkspertizDetay_Sonuc]
GO
ALTER TABLE [dbo].[EkspertizSonuc]  WITH CHECK ADD  CONSTRAINT [FK_EkspertizSonuc_Personel] FOREIGN KEY([personel_id])
REFERENCES [dbo].[Personel] ([personel_id])
GO
ALTER TABLE [dbo].[EkspertizSonuc] CHECK CONSTRAINT [FK_EkspertizSonuc_Personel]
GO
ALTER TABLE [dbo].[EkspertizSonuc]  WITH CHECK ADD  CONSTRAINT [FK_EkspertizSonuc_Randevu] FOREIGN KEY([randevu_id])
REFERENCES [dbo].[Randevu] ([randevu_id])
GO
ALTER TABLE [dbo].[EkspertizSonuc] CHECK CONSTRAINT [FK_EkspertizSonuc_Randevu]
GO
ALTER TABLE [dbo].[Musteri]  WITH CHECK ADD  CONSTRAINT [FK_Musteri_Kullanici] FOREIGN KEY([kullanici_id])
REFERENCES [dbo].[Kullanici] ([kullanici_id])
GO
ALTER TABLE [dbo].[Musteri] CHECK CONSTRAINT [FK_Musteri_Kullanici]
GO
ALTER TABLE [dbo].[Odeme]  WITH CHECK ADD  CONSTRAINT [FK_Odeme_Randevu] FOREIGN KEY([randevu_id])
REFERENCES [dbo].[Randevu] ([randevu_id])
GO
ALTER TABLE [dbo].[Odeme] CHECK CONSTRAINT [FK_Odeme_Randevu]
GO
ALTER TABLE [dbo].[Personel]  WITH CHECK ADD  CONSTRAINT [FK_Personel_Kullanici] FOREIGN KEY([kullanici_id])
REFERENCES [dbo].[Kullanici] ([kullanici_id])
GO
ALTER TABLE [dbo].[Personel] CHECK CONSTRAINT [FK_Personel_Kullanici]
GO
ALTER TABLE [dbo].[Randevu]  WITH CHECK ADD  CONSTRAINT [FK_Randevu_Arac] FOREIGN KEY([arac_id])
REFERENCES [dbo].[Arac] ([arac_id])
GO
ALTER TABLE [dbo].[Randevu] CHECK CONSTRAINT [FK_Randevu_Arac]
GO
ALTER TABLE [dbo].[Randevu]  WITH CHECK ADD  CONSTRAINT [FK_Randevu_Musteri] FOREIGN KEY([musteri_id])
REFERENCES [dbo].[Musteri] ([musteri_id])
GO
ALTER TABLE [dbo].[Randevu] CHECK CONSTRAINT [FK_Randevu_Musteri]
GO
ALTER TABLE [dbo].[Randevu]  WITH CHECK ADD  CONSTRAINT [FK_Randevu_Paket] FOREIGN KEY([paket_id])
REFERENCES [dbo].[EkspertizPaketi] ([paket_id])
GO
ALTER TABLE [dbo].[Randevu] CHECK CONSTRAINT [FK_Randevu_Paket]
GO
ALTER TABLE [dbo].[Randevu]  WITH CHECK ADD  CONSTRAINT [FK_Randevu_Sube] FOREIGN KEY([sube_id])
REFERENCES [dbo].[Sube] ([sube_id])
GO
ALTER TABLE [dbo].[Randevu] CHECK CONSTRAINT [FK_Randevu_Sube]
GO
/****** Nesnesi: StoredProcedure [dbo].[SP_Musteri_Randevu_Getir] Betik Tarihi: 29.06.2026 15:01:18 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_Musteri_Randevu_Getir]
    @MusteriAd NVARCHAR(50)
AS
BEGIN
    SELECT 
        r.randevu_id,
        k.ad + ' ' + k.soyad AS musteri_ad_soyad,
        a.plaka,
        a.marka,
        a.model,
        ep.paket_adi,
        ep.fiyat,
        s.sube_adi,
        r.randevu_tarihi,
        r.randevu_saati,
        r.durum
    FROM Randevu r
    INNER JOIN Musteri m ON r.musteri_id = m.musteri_id
    INNER JOIN Kullanici k ON m.kullanici_id = k.kullanici_id
    INNER JOIN Arac a ON r.arac_id = a.arac_id
    INNER JOIN EkspertizPaketi ep ON r.paket_id = ep.paket_id
    INNER JOIN Sube s ON r.sube_id = s.sube_id
    WHERE k.ad LIKE '%' + @MusteriAd + '%';
END;
GO


