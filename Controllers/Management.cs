using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OtoEkspertizRandevuSistemi.Controllers;
public partial class HomeController
{
    [Authorize(Roles="Admin"),HttpGet] public IActionResult Yonetim()=>View();
    [Authorize(Roles=Staff),HttpGet] public IActionResult Musteriler(string? q){
        var rows=db.Rows<Kullanici>().Where(k=>k.Rol=="Musteri");
        if(!string.IsNullOrWhiteSpace(q))rows=rows.Where(k=>k.Email.Contains(q)||k.Ad.Contains(q)||k.Soyad.Contains(q));
        return View(rows.OrderBy(k=>k.Ad).ToList());
    }
    [Authorize(Roles="Admin"),HttpPost] public IActionResult Paket(int id,string ad,string aciklama,int fiyat){
        if(!ModelState.IsValid||!Good(ad,100)||!Good(aciklama,255)||fiyat is <1 or >99999999)return Back("Paket bilgilerini kontrol edin.","Yonetim");
        var p=id==0?new EkspertizPaketi():db.Rows<EkspertizPaketi>().SingleOrDefault(p=>p.PaketId==id);
        if(p==null)return NotFound();
        p.PaketAdi=ad.Trim();p.Aciklama=aciklama.Trim();p.Fiyat=fiyat;
        if(id==0)db.Add(p);else db.Changed();
        return Back("Paket kaydedildi.","Yonetim");
    }
    [Authorize(Roles="Admin"),HttpPost] public IActionResult SubeKaydet(int id,string ad,string adres,string? telefon){
        if(!Good(ad,100)||!Good(adres,255)||(telefon!=null&&!Phone(telefon)))return Back("Şube bilgilerini kontrol edin.","Yonetim");
        var b=id==0?new Sube():db.Rows<Sube>().SingleOrDefault(b=>b.SubeId==id);
        if(b==null)return NotFound();
        b.SubeAdi=ad.Trim();b.Adres=adres.Trim();b.Telefon=telefon;
        if(id==0)db.Add(b);else db.Changed();
        return Back("Şube kaydedildi.","Yonetim");
    }
    [Authorize(Roles="Admin"),HttpPost] public IActionResult Kaldir(int id,string tur){
        if(tur=="Paket"&&!db.Rows<Randevu>().Any(r=>r.PaketId==id)&&db.Rows<EkspertizPaketi>().Count()>1){
            var p=db.Rows<EkspertizPaketi>().SingleOrDefault(p=>p.PaketId==id);
            if(p==null)return NotFound();
            db.Remove(p);
        }else if(tur=="Sube"&&!db.Rows<Randevu>().Any(r=>r.SubeId==id)&&db.Rows<Sube>().Count()>1){
            var b=db.Rows<Sube>().SingleOrDefault(b=>b.SubeId==id);
            if(b==null)return NotFound();
            db.Remove(b);
        }else return Back("Son kayıt veya randevuda kullanılan kayıt silinemez.","Yonetim");
        return Back("Kayıt kaldırıldı.","Yonetim");
    }
    [Authorize(Roles="Admin"),HttpPost] public IActionResult Yetki(int id){
        var u=db.Rows<Kullanici>().SingleOrDefault(k=>k.KullaniciId==id);
        if(u==null||u.Rol is not ("Personel" or "Pasif"))return NotFound();
        u.Rol=u.Rol=="Pasif"?"Personel":"Pasif";db.Changed();
        return Back("Personel erişimi güncellendi.","Yonetim");
    }
}
