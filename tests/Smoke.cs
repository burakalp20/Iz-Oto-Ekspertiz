
using System.Net;
using System.Text.RegularExpressions;
using static OtoEkspertizRandevuSistemi.Controllers.HomeController;

public static class Smoke
{
    public static async Task Run(TestServer server,string adminPassword){
        HttpClient Client()=>server.Client();
        using var customer=Client();using var other=Client();using var admin=Client();using var staff=Client();
        int checks=0;
        void Check(bool valid,string label){
            if(!valid)throw new Exception("FAIL "+label);
            Console.WriteLine("OK "+(++checks)+" "+label);
        }
        async Task<string> Get(HttpClient c,string page,int status=200){
            var reply=await c.GetAsync(page);
            Check((int)reply.StatusCode==status,page+" "+reply.StatusCode);
            return WebUtility.HtmlDecode(await reply.Content.ReadAsStringAsync());
        }
        async Task Post(HttpClient c,string page,string form,string dest="Panel",int status=302){
            var html=await Get(c,dest);
            var token=Regex.Match(html,"name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
            if(token=="")throw new Exception("Token "+dest);
            var fields=(form+"&__RequestVerificationToken="+token).Split('&').Select(s=>s.Split('=',2)).Select(a=>KeyValuePair.Create(a[0],a[1]));
            var reply=await c.PostAsync(page,new FormUrlEncodedContent(fields));
            Check((int)reply.StatusCode==status,page+" "+reply.StatusCode);
        }
        const string user="ad=Çağrı&soyad=Öztürk&telefon=05551112233&password=Test123456&email=";
        async Task Login(HttpClient c,string mail,string pass="Test123456"){
            await Post(c,"Giris","email="+mail+"&password="+pass,"Giris");
            await Get(c,"Panel");
        }
        await Get(customer,"/");
        await Get(customer,"/css/site.css");
        await Get(customer,"/js/site.js");
        await Get(customer,"/Data/records.json",404);
        await Get(customer,"Panel",302);
        Check((int)(await customer.PostAsync("Kayit",new StringContent(""))).StatusCode==400,"CSRF");
        await Login(admin,"admin@oto.local",adminPassword);
        await Post(admin,"PersonelEkle",user+"staff@example.org&uzmanlik=Motor","Yonetim");
        await Login(staff,"staff@example.org");
        await Get(staff,"Yonetim",302);
        await Post(admin,"Paket","id=0&ad=Test&aciklama=Kontrol&fiyat=2500","Yonetim");
        await Post(admin,"SubeKaydet","id=0&ad=Test&adres=Test","Yonetim");
        foreach(var c in new[]{customer,other}){
            var mail=c==customer?"a@example.org":"b@example.org";
            await Post(c,"Kayit",user+mail,"Kayit");
            await Login(c,mail);
            await Get(c,"Hesap");
            await Post(c,"AracKaydet","marka=Test&model=Deneme&yil=2020&km=1000&yakit=Benzin&plaka="+(c==customer?"41XYZ12":"34XYZ12"));
            await Get(c,"Araclar");
            await Get(c,"Yeni");
        }
        await Get(staff,"Musteriler");
        var form="sube=1&paket=1&tarih="+Today.AddDays(1).ToString("yyyy-MM-dd")+"&saat=10&arac=";
        await Post(customer,"Rezervasyon",form+"2","Panel",404);
        await Post(customer,"Rezervasyon",form+"1");
        await Post(other,"Rezervasyon",form+"2");
        Check((await Get(other,"Yeni")).Contains("saat dolu"),"double booking");
        await Get(other,"Detay/1",404);
        await Post(other,"Iptal/1","id=1","Panel",404);
        await Post(customer,"Onay/1","id=1");
        Check((await Get(customer,"Detay/1")).Contains("Beklemede"),"role restriction");
        await Post(staff,"Onay/1","id=1");
        await Post(staff,"Tahsil/1","yontem=Kart");
        await Post(staff,"Sonuc/1","genel=İyi&notlar=Sorun görülmedi"+string.Concat(Checks.Select(_=>"&durum=İyi&detay=")));
        var report=await Get(customer,"Detay/1");
        Check(report.Contains("Sorun görülmedi")&&report.Contains("Ödendi / Kart")&&report.Contains("PDF indir")&&Checks.All(report.Contains),"report");
        await Get(other,"Detay/1",404);
        await Post(customer,"Rezervasyon",form.Replace("saat=10","saat=11")+"1");
        await Post(customer,"Iptal/2","id=2");
        Check((await Get(customer,"Detay/2")).Contains("İptal"),"cancel");
        await Post(other,"Rezervasyon",form.Replace("saat=10","saat=11")+"2");
        await Get(other,"Detay/3");
        await Post(admin,"Yetki/2","id=2");
        await Get(staff,"Panel",302);
        await Post(customer,"Hesap","ad=Deneme&soyad=Test&telefon=05551112222&password=Test123456&yeni=NewPass1234");
        Check((await Get(customer,"Panel")).Contains("Deneme Test"),"profile");
        await Post(customer,"Cikis","id=0");
        await Get(customer,"Panel",302);
        await Login(customer,"a@example.org","NewPass1234");
        await Get(customer,"Detay/1");
        Console.WriteLine("PASS "+checks);
    }
}



