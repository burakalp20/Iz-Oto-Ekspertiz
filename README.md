# İz Oto Ekspertiz

**Oto Ekspertiz Randevu Alma ve Sonuç Görme Sistemi**

Müşteriler araçlarını kaydeder, şube ve ekspertiz paketi seçerek uygun bir saate randevu alır. Personel kontrolleri tamamladığında müşteri, her kontrolün sonucunu ve uzmanın notlarını kendi hesabında görebilir, raporunu PDF olarak indirebilir.

**C# · .NET 9 · ASP.NET Core MVC · Entity Framework Core · SQL Server · Razor · JavaScript**

[Hızlı başlangıç](#hızlı-başlangıç) · [Örnek kullanım](#örnek-kullanım) · [Veri depolama](#veri-depolama) · [Testler](#testler)

## Roller ve yetkiler

| Rol | Yapabildiği işlemler |
| --- | --- |
| Müşteri | Araç ekler, kendi randevularını oluşturur ve takip eder. Uygun randevuları iptal eder, yayımlanan raporları görüntüler ve indirir. |
| Personel | Müşteri ve araç geçmişini inceler, randevuları onaylar veya iptal eder. Tahsilatı kaydeder, kontrol sonuçlarını girer ve raporu yayımlar. |
| Yönetici | Şubeleri, paketleri ve personel erişimini yönetir. Randevuları takip eder, onaylar veya iptal eder. Tahsilatları kaydeder ve toplam tahsilatı görür. |

## Randevu akışı

```mermaid
flowchart TD
    A[Müşteri randevu oluşturur] --> B[Beklemede]
    B -->|Personel veya yönetici onaylar| C[Onaylandı]
    B -->|İptal| D[İptal edildi]
    C -->|İptal| D
    C -->|Personel raporu yayımlar| E[Tamamlandı]
    D --> F[Saat yeniden açılır]
    E --> G[Müşteri raporu görüntüler veya indirir]
```

- Randevular Türkiye saatiyle her gün **09.00–17.00** arasında tam saatlerde, en fazla 90 gün sonrasına alınabilir.
- Bir şubede aynı saatte yalnızca bir aktif randevu olabilir. Müşteri de aynı saat için farklı şubelerde ikinci bir randevu oluşturamaz.
- Müşteri, saati gelmemiş ve ödeme alınmamış bir randevuyu beklemede veya onaylandı durumundayken iptal edebilir.
- Paket ücreti rezervasyon anında ödeme kaydına yazılır. Sonraki fiyat değişiklikleri mevcut kaydın tutarını değiştirmez.
- Şubede alınan nakit, kart veya havale ödemeleri kaydedilir. Uygulama para transferi yapmaz ve kart bilgisi toplamaz.

## Hızlı başlangıç

### Kaynak koddan çalıştırma

.NET 9 SDK kurulu bir bilgisayarda `OtoEkspertizRandevuSistemi.csproj` dosyasının bulunduğu klasörde terminal açın. ZIP paketini kullanıyorsanız bu klasör `Kaynak` dizinidir.

```powershell
dotnet restore
dotnet run --no-launch-profile --urls http://localhost:5141
```

Tarayıcıdan [http://localhost:5141](http://localhost:5141) adresine gidin. Varsayılan yerel modda SQL Server kurulumu gerekmez.

### Hazır Windows paketini çalıştırma

ASP.NET Core Runtime 9 veya .NET 9 SDK kurulu olmalıdır. ZIP arşivini yazılabilir bir klasöre çıkarın, ana dizindeki `Baslat.bat` dosyasını çalıştırın ve konsolu açık bırakın. Uygulamayı durdurmak için konsolda `Ctrl+C` kullanın.

> [!IMPORTANT]
> İlk açılışta **admin@oto.local** hesabı için rastgele bir parola oluşturulur. Parola konsolda yalnızca bir kez gösterilir. Parolayı kaydedin ve ilk girişte **Hesabım** sayfasından değiştirin.

## Örnek kullanım

Sistemi baştan sona denemek için üç ayrı tarayıcı profili kullanabilir veya her adımda çıkış yaparak hesap değiştirebilirsiniz.

1. **Yönetici** hesabıyla giriş yapın. **Yönetim → Personel ekle** bölümünden bir uzman hesabı oluşturun.
2. **Müşteri** olarak kayıt olun. **Araçlarım** ekranından örneğin `41 ABC 123` plakalı bir araç ekleyin.
3. **Yeni randevu** ekranında araç, paket, şube ve tarih seçin. Uygun bir saati işaretleyip randevuyu oluşturun.
4. **Personel** hesabıyla plakayı arayın, randevu detayını açın ve randevuyu onaylayın. Ödeme alındıysa tahsilat yöntemini kaydedin.
5. Motor, kaporta, boya, fren, süspansiyon, elektronik ve yol testi sonuçlarını girin. Paket dışındaki kontroller için **Kapsam dışı** seçin. Genel değerlendirmeyi yazıp raporu yayımlayın.
6. **Müşteri** hesabına dönün. **Randevular → Rapor** bölümünde sonuçları inceleyin. **PDF indir** veya **Yazdır** seçeneğini kullanın.

Yayımlanan rapor uygulama üzerinden değiştirilemez. Yayımlamadan önce kontrol notlarını gözden geçirin.

## Veri depolama

| Mod | Kullanım | Kayıt konumu |
| --- | --- | --- |
| `Local` | Tek bilgisayarda geliştirme ve tanıtım | Çalıştırılan uygulamanın `Data/records.json` dosyası |
| `SqlServer` | SQL Server ile ilişkisel veri saklama | `ConnectionStrings.DefaultConnection` ile seçilen veritabanı |

Kaynak koddan çalıştırılan sürüm ve hazır sürüm ayrı `Data` klasörleri kullanır. Yerel moddan SQL Server’a geçildiğinde kayıtlar kendiliğinden taşınmaz.

### SQL Server kurulumu

Uygulamayı durdurun. Kaynak kodla çalışıyorsanız proje kökündeki, hazır sürümle çalışıyorsanız `Yayin` dizinindeki `appsettings.json` dosyasında aşağıdaki alanları güncelleyin. Diğer ayarları koruyun.

```json
{
  "Storage": "SqlServer",
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=OtoEkspertizDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Örnek bağlantı yerel SQL Express örneğini ve Windows kimlik doğrulamasını kullanır. Sunucu adını kendi ortamınıza göre düzenleyin.

- **Yeni kurulumda** EF Core gerekli izinlerle tabloları oluşturabilir. Görünüm ve saklı yordamı da kurmak için ilk çalıştırmadan önce `SQL/oto_ekspertiz_database.sql` betiğini SSMS üzerinden çalıştırabilirsiniz.
- **Mevcut veritabanında** önce yedek alın. Yeni veritabanı oluşturan kurulum betiğini tekrar çalıştırmayın. Önceki sürümde açık metin olarak saklanmış parolalarla giriş yapılamaz.

> [!WARNING]
> `Data/` klasörü kullanıcı kayıtlarını ve oturum anahtarlarını içerir. Bu klasörü GitHub’a yüklemeyin. Varsayılan ayarlar yerel kullanım içindir.

## Proje yapısı

| Dosya veya klasör | Sorumluluk |
| --- | --- |
| `Program.cs` | Uygulama başlangıcı, oturumlar, yetkilendirme ve yönlendirme |
| `Controllers/HomeController.cs` | Hesap, araç, randevu, tahsilat ve rapor işlemleri |
| `Controllers/Management.cs` | Şube, paket, müşteri ve personel yönetimi |
| `Models/` | Veri modelleri ve EF Core veritabanı bağlamı |
| `Services/Store.cs` | Yerel dosya ve SQL Server üzerinden veri okuma ve yazma |
| `Views/` | Razor sayfaları ve ortak arayüz bileşenleri |
| `wwwroot/` | Stil dosyaları, saat seçimi ve tarayıcıda PDF oluşturma |
| `SQL/` | SQL Server kurulum betiği |
| `tests/` | Süreç içi HTTP sunucusu ve otomatik kontroller |

## Testler

Hazır pakette `Test.bat` dosyasını çalıştırın. Kaynak kod için proje dizininde şu komutu kullanın.

```powershell
dotnet run --no-launch-profile -- --self-test
```

Testler geçici bir veri klasörü ve süreç içi HTTP sunucusu kullanır. Kayıt, giriş, yetki denetimi, başka müşterinin raporuna erişimin engellenmesi, saat çakışması, iptal sonrası yeniden rezervasyon, tahsilat, rapor yayımlama ve parola değişikliği kontrol edilir.

**Son yerel test sonucu** `PASS 87` olarak kaydedildi. Bu sayı, HTTP yanıtları dahil 87 doğrulamayı kapsar. SQL Express bağlantısı, tarayıcıdaki görsel yerleşim ve PDF indirme işlemi ayrıca doğrulanmalıdır.

