using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Globalization;

namespace OtoEkspertizRandevuSistemi.Controllers;

[Authorize]
public partial class HomeController(Store db,PasswordHasher<Kullanici> hasher):Controller
{
    const string Staff="Admin,Personel";
    int Uid=>int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    int Customer=>db.Rows<Musteri>().Single(m=>m.KullaniciId==Uid).MusteriId;
    bool Client=>User.IsInRole("Musteri");
    static bool Good(string? s,int max)=>!string.IsNullOrWhiteSpace(s)&&s.Length<=max;
    static bool ValidMail(string? email)=>Good(email,100)&&MailAddress.TryCreate(email,out var mail)&&mail.Address==email;
    static bool Strong(string? pass)=>Good(pass,100)&&pass!.Length>=8;
    IActionResult Back(string message,string page="Panel",int? id=null){
        TempData["Notice"]=message;
        return RedirectToAction(page,new{id});
    }
    [AllowAnonymous,HttpGet] public IActionResult Index()=>View();
    [AllowAnonymous,HttpGet] public IActionResult Giris()=>View();
    [AllowAnonymous,HttpGet] public IActionResult Kayit()=>View();
    async Task SignIn(Kullanici u){
        Claim[] claims=[new(ClaimTypes.NameIdentifier,u.KullaniciId.ToString()),new(ClaimTypes.Name,u.Ad+" "+u.Soyad),
            new(ClaimTypes.Role,u.Rol),new("stamp",Stamp(u))];
        await HttpContext.SignInAsync("Oturum",new ClaimsPrincipal(new ClaimsIdentity(claims,"Oturum")));
    }
    public static string Stamp(Kullanici u)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(u.Sifre)));
    [AllowAnonymous,HttpPost]
    public async Task<IActionResult> Giris(string email,string password){
        if(ValidMail(email)&&Strong(password)){
            email=email.ToLowerInvariant();
            var u=db.Rows<Kullanici>().SingleOrDefault(k=>k.Email==email);
            if(u!=null && u.Rol is "Admin" or "Musteri" or "Personel" && Store.Verify(hasher,u,password)){
                await SignIn(u);
                return RedirectToAction("Panel");
            }
        }
        return Back("E-posta veya parola hatalı.","Giris");
    }
    [HttpPost] public async Task<IActionResult> Cikis(){
        await HttpContext.SignOutAsync("Oturum");
        return RedirectToAction("Index");
    }
    [AllowAnonymous,HttpPost]
    public IActionResult Kayit(string ad,string soyad,string email,string password,string telefon)
        =>Create(ad,soyad,email,password,telefon,null,false);

    [Authorize(Roles="Admin"),HttpPost]
    public IActionResult PersonelEkle(string ad,string soyad,string email,string password,string telefon,string uzmanlik)
        =>Create(ad,soyad,email,password,telefon,uzmanlik,true);

    static bool Phone(string? number)=>number!=null&&Regex.IsMatch(number,@"^\+?[0-9]{10,15}$");
    IActionResult Create(string ad,string soyad,string email,string password,string telefon,string? uzmanlik,bool staff){
        var page=staff?"Yonetim":"Kayit";
        if(!Good(ad,50)||!Good(soyad,50)||!ValidMail(email)||!Strong(password)||!Phone(telefon)||(staff&&!Good(uzmanlik,100)))
            return Back("Ad, e-posta, telefon ve en az 8 karakterli parolayı kontrol edin.",page);
        email=email.ToLowerInvariant();
        if(db.Rows<Kullanici>().Any(k=>k.Email==email))return Back("Bu e-posta zaten kayıtlı.",page);
        var u=new Kullanici{Ad=ad.Trim(),Soyad=soyad.Trim(),Telefon=telefon,Email=email,Rol=staff?"Personel":"Musteri"};
        u.Sifre=hasher.HashPassword(u,password);
        db.Add(u);
        if(staff)db.Add(new Personel{KullaniciId=u.KullaniciId,Uzmanlik=uzmanlik});
        else db.Add(new Musteri{KullaniciId=u.KullaniciId});
        return Back(staff?"Personel kaydedildi.":"Kaydınız tamamlandı. Giriş yapabilirsiniz.",staff?page:"Giris");
    }
    [HttpGet] public IActionResult Hesap()=>View(db.Rows<Kullanici>().Single(k=>k.KullaniciId==Uid));
    [HttpPost] public async Task<IActionResult> Hesap(string ad,string soyad,string telefon,string password,string? yeni){
        var u=db.Rows<Kullanici>().Single(k=>k.KullaniciId==Uid);
        if(!Good(ad,50)||!Good(soyad,50)||!Phone(telefon)||!Strong(password)||!Store.Verify(hasher,u,password)||(yeni!=null&&!Strong(yeni)))
            return Back("Bilgilerinizi ve mevcut parolanızı kontrol edin.","Hesap");
        u.Ad=ad.Trim(); u.Soyad=soyad.Trim();u.Telefon=telefon;
        if(yeni!=null)u.Sifre=hasher.HashPassword(u,yeni);
        db.Changed();
        await SignIn(u);
        return Back("Hesabınız güncellendi.","Hesap");
    }
    IQueryable<Randevu> Visible(){
        var rows=db.Rows<Randevu>();
        if(!Client)return rows;
        var id=Customer;
        return rows.Where(r=>r.MusteriId==id);
    }
    [HttpGet] public IActionResult Panel(string? q,string? durum){
        var rows=Visible();
        if(!string.IsNullOrWhiteSpace(q)){
            var plate=q.Replace(" ","").ToUpperInvariant();
            var ids=db.Rows<Arac>().Where(a=>a.Plaka.Contains(plate)).Select(a=>a.AracId);
            rows=rows.Where(r=>ids.Contains(r.AracId));
        }
        if(durum!=null)rows=rows.Where(r=>r.Durum==durum);
        return View(rows.OrderByDescending(r=>r.RandevuTarihi).ThenByDescending(r=>r.RandevuSaati).ToList());
    }
    [HttpGet] public IActionResult Detay(int id){
        var row=Visible().SingleOrDefault(r=>r.RandevuId==id);
        return row==null?NotFound():View(row);
    }
    [Authorize(Roles="Musteri"),HttpGet] public IActionResult Araclar()=>View(db.Rows<Arac>().Where(a=>a.MusteriId==Customer).ToList());
    [Authorize(Roles="Musteri"),HttpPost]
    public IActionResult AracKaydet(string plaka,string marka,string model,int yil,int km,string yakit,int id=0){
        var plate=(plaka??"").Replace(" ","").ToUpperInvariant();
        if(!ModelState.IsValid||!Regex.IsMatch(plate,@"^(0[1-9]|[1-7][0-9]|8[01])[A-Z]{1,3}[0-9]{2,5}$")||
            !Good(marka,50)||!Good(model,50)||!Good(yakit,30)||yil<1900||yil>DateTime.Today.Year+1||km<0)
            return Back("Plaka veya araç bilgileri geçersiz.","Araclar");
        var a=id==0?new Arac{MusteriId=Customer}:db.Rows<Arac>().SingleOrDefault(a=>a.AracId==id&&a.MusteriId==Customer);
        if(a==null)return NotFound();
        if(db.Rows<Arac>().Any(x=>x.Plaka==plate&&x.AracId!=id))return Back("Plaka zaten kayıtlı.","Araclar");
        if(id!=0&&db.Rows<Randevu>().Any(r=>r.AracId==id))return Back("Geçmişi olan araç değiştirilemez.","Araclar");
        a.Plaka=plate;a.Marka=marka.Trim();a.Model=model.Trim();a.Kilometre=km;a.Yil=yil;a.YakitTuru=yakit;
        if(id==0)db.Add(a);else db.Changed();
        return Back("Araç kaydedildi.","Araclar");
    }
    [Authorize(Roles="Musteri"),HttpPost] public IActionResult AracSil(int id){
        var a=db.Rows<Arac>().SingleOrDefault(a=>a.AracId==id&&a.MusteriId==Customer);
        if(a==null)return NotFound();
        if(db.Rows<Randevu>().Any(r=>r.AracId==id))return Back("Geçmişi olan araç silinemez.","Araclar");
        db.Remove(a);
        return Back("Araç kaldırıldı.","Araclar");
    }
    public static DateTime Now=>TimeZoneInfo.ConvertTimeBySystemTimeZoneId(DateTime.UtcNow,"Turkey Standard Time");
    public static DateOnly Today=>DateOnly.FromDateTime(Now);
    [Authorize(Roles="Musteri"),HttpGet]
    public IActionResult Yeni(int? sube,DateOnly? tarih,int? paket,int? arac){
        if(!db.Rows<Arac>().Any(a=>a.MusteriId==Customer))return Back("Önce aracınızı ekleyin.","Araclar");
        var branch=sube??db.Rows<Sube>().OrderBy(b=>b.SubeId).First().SubeId;
        var day=tarih??Today.AddDays(1);
        ViewBag.Branch=branch;ViewBag.Day=day;ViewBag.Package=paket;ViewBag.Car=arac;
        var busy=db.Rows<Randevu>().Where(r=>r.RandevuTarihi==day&&r.Durum!="İptal"&&(r.SubeId==branch||r.MusteriId==Customer)).Select(r=>r.RandevuSaati).ToList();
        return View(busy);
    }
    [Authorize(Roles="Musteri"),HttpPost]
    public IActionResult Rezervasyon(int sube,int paket,int arac,DateOnly tarih,int saat){
        if(!ModelState.IsValid||saat is <9 or >17||tarih>Today.AddDays(90)||tarih.ToDateTime(new TimeOnly(saat,0))<=Now)
            return Back("Önümüzdeki 90 gün içinde uygun bir saat seçin.","Yeni");
        var p=db.Rows<EkspertizPaketi>().SingleOrDefault(p=>p.PaketId==paket);
        if(p==null||!db.Rows<Sube>().Any(b=>b.SubeId==sube)||!db.Rows<Arac>().Any(a=>a.AracId==arac&&a.MusteriId==Customer))return NotFound();
        var time=new TimeOnly(saat,0);
        if(db.Rows<Randevu>().Any(r=>r.RandevuTarihi==tarih&&r.RandevuSaati==time&&r.Durum!="İptal"&&(r.SubeId==sube||r.MusteriId==Customer)))
            return Back("Bu saat dolu. Başka bir saat seçin.","Yeni");
        var row=db.Add(new Randevu{MusteriId=Customer,SubeId=sube,PaketId=paket,AracId=arac,RandevuTarihi=tarih,RandevuSaati=time,Durum="Beklemede"});
        db.Add(new Odeme{RandevuId=row.RandevuId,Tutar=p.Fiyat,OdemeDurumu="Beklemede"});
        return Back("Randevunuz oluşturuldu.","Detay",row.RandevuId);
    }
    [HttpPost] public IActionResult Iptal(int id){
        var r=Visible().SingleOrDefault(r=>r.RandevuId==id);
        if(r==null)return NotFound();
        if(r.Durum is not ("Beklemede" or "Onaylandı")||(Client&&r.RandevuTarihi.ToDateTime(r.RandevuSaati)<=Now))
            return Back("Randevu iptal edilemez.","Detay",id);
        var o=db.Rows<Odeme>().SingleOrDefault(o=>o.RandevuId==id);
        if(o?.OdemeTarihi!=null)return Back("Ödeme alınmış randevu iptal edilemez.","Detay",id);
        if(o!=null)o.OdemeDurumu="İptal";
        r.Durum="İptal"; db.Changed();
        return Back("Randevu iptal edildi.");
    }
    [Authorize(Roles=Staff),HttpPost] public IActionResult Onay(int id){
        var r=Visible().SingleOrDefault(r=>r.RandevuId==id);
        if(r==null||r.Durum!="Beklemede")return NotFound();
        r.Durum="Onaylandı";db.Changed();
        return Back("Randevu onaylandı.","Detay",id);
    }
    [Authorize(Roles=Staff),HttpPost] public IActionResult Tahsil(int id,string yontem){
        var r=Visible().SingleOrDefault(r=>r.RandevuId==id);
        if(r==null||r.Durum is not ("Onaylandı" or "Tamamlandı")||yontem is not ("Nakit" or "Kart" or "Havale"))return NotFound();
        var o=db.Rows<Odeme>().SingleOrDefault(o=>o.RandevuId==id);
        if(o==null)o=db.Add(new Odeme{RandevuId=id,Tutar=db.Rows<EkspertizPaketi>().Single(p=>p.PaketId==r.PaketId).Fiyat,OdemeDurumu="Beklemede"});
        if(o.OdemeTarihi!=null)return Back("Ödeme zaten kayıtlı.","Detay",id);
        o.OdemeTarihi=Today;o.OdemeDurumu="Ödendi / "+yontem;db.Changed();
        return Back("Tahsilat kaydedildi.","Detay",id);
    }
    public static readonly string[] Checks=["Motor","Kaporta","Boya","Fren","Süspansiyon","Elektronik","Yol testi"];
    public static readonly string[] Results=["İyi","Takip gerekli","Onarım gerekli","Kapsam dışı"];
    [Authorize(Roles="Personel"),HttpPost]
    public IActionResult Sonuc(int id,string genel,string notlar,string[] durum,string?[] detay){
        var r=Visible().SingleOrDefault(r=>r.RandevuId==id);
        if(r==null||r.Durum!="Onaylandı"||db.Rows<EkspertizSonuc>().Any(s=>s.RandevuId==id))return NotFound();
        if(!Results.Take(3).Contains(genel)||!Good(notlar,600)||durum.Length!=Checks.Length||detay.Length!=Checks.Length||
            durum.Any(d=>!Results.Contains(d))||durum.All(d=>d==Results.Last())||detay.Any(d=>d?.Length>120))
            return Back("Kontrol sonuçlarını ve genel değerlendirmeyi doldurun.","Detay",id);
        var person=db.Rows<Personel>().Single(p=>p.KullaniciId==Uid);
        r.Durum="Tamamlandı";
        var result=db.Add(new EkspertizSonuc{RandevuId=id,PersonelId=person.PersonelId,GenelDurum=genel,Aciklama=notlar,SonucTarihi=Today});
        for(int i=0;i<Checks.Length;i++)db.Add(new EkspertizDetay{SonucId=result.SonucId,KontrolAdi=Checks[i],Durum=durum[i],Aciklama=detay[i]});
        return Back("Rapor müşteriye açıldı.","Detay",id);
    }
}
