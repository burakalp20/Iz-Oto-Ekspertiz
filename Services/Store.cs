using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using System.Security.Cryptography;

// One unit of work per request. SQL uses the original schema, local mode stores flat rows.
public sealed class Store(OtoEkspertizDbContext db, IConfiguration config, DirectoryInfo dir)
{
    public bool Local {get;}=config["Storage"] switch {
        "Local"=>true,"SqlServer"=>false,_=>throw new InvalidOperationException("Storage ayarı geçersiz.")};
    readonly string path=Path.Combine(dir.FullName,"records.json");
    readonly Dictionary<Type,object> tables=new();
    JsonObject document=new();
    public bool Dirty {get;private set;}
    static readonly JsonSerializerOptions JsonOptions=new(){TypeInfoResolver=new DefaultJsonTypeInfoResolver{
        Modifiers={ info=>{
            if(info.Kind!=JsonTypeInfoKind.Object)return;
            foreach(var p in info.Properties.ToArray())
                if(p.PropertyType!=typeof(string)&&!p.PropertyType.IsValueType)info.Properties.Remove(p);
        }}
    }};
    public IDbContextTransaction? Begin(bool write){
        if(!Local)return write?db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable):null;
        if(File.Exists(path))document=JsonNode.Parse(File.ReadAllBytes(path))!.AsObject();
        return null;
    }
    public IQueryable<T> Rows<T>() where T:class {
        if(!Local)return db.Set<T>();
        if(!tables.TryGetValue(typeof(T),out var list))
            tables[typeof(T)]=list=document[typeof(T).Name]?.Deserialize<List<T>>(JsonOptions)??new List<T>();
        return ((List<T>)list).AsQueryable();
    }
    public void Changed()=>Dirty=true;
    public T Add<T>(T row) where T:class {
        Changed();
        if(!Local){db.Add(row); db.SaveChanges();return row;}
        var all=Rows<T>();
        var key=db.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties.Single().PropertyInfo!;
        var counter=typeof(T).Name+"Next";
        var id=document[counter]?.GetValue<int>()??(all.AsEnumerable().Select(t=>(int)key.GetValue(t)!).DefaultIfEmpty().Max()+1);
        key.SetValue(row,id);
        document[counter]=id+1;
        ((List<T>)tables[typeof(T)]).Add(row);
        return row;
    }
    public void Remove<T>(T row) where T:class {
        Changed();
        if(Local)((List<T>)tables[typeof(T)]).Remove(row);
        else db.Remove(row);
    }
    public void Save(){
        if(!Local){db.SaveChanges();return;}
        foreach(var (type,list) in tables)document[type.Name]=JsonSerializer.SerializeToNode(list,JsonOptions);
        File.WriteAllBytes(path+".tmp",JsonSerializer.SerializeToUtf8Bytes(document));
        File.Move(path+".tmp",path,true);
    }
    public static bool Verify(PasswordHasher<Kullanici> hasher,Kullanici account,string password){
        try{return hasher.VerifyHashedPassword(account,account.Sifre,password)!=PasswordVerificationResult.Failed;}
        catch(FormatException){return false;}
    }
    public string? Initialize(PasswordHasher<Kullanici> hasher){
        if(!Local)db.Database.EnsureCreated();
        using var tx=Begin(true);
        if(!Rows<Sube>().Any()){
            Add(new Sube{SubeAdi="İzmit",Adres="Sanayi Mahallesi, İzmit / Kocaeli"});
            Add(new Sube{SubeAdi="Gebze",Adres="Merkez, Gebze / Kocaeli"});
        }
        if(!Rows<EkspertizPaketi>().Any()){
            Add(new EkspertizPaketi{PaketAdi="Temel",Aciklama="Motor, kaporta ve boya kontrolleri",Fiyat=1800});
            Add(new EkspertizPaketi{PaketAdi="Standart",Aciklama="Temel kontroller, fren ve süspansiyon",Fiyat=2900});
            Add(new EkspertizPaketi{PaketAdi="Kapsamlı",Aciklama="Standart kontroller, elektronik ve yol testi",Fiyat=4200});
        }
        string? pass=null;
        if(!Rows<Kullanici>().Any(k=>k.Rol=="Admin" && k.Sifre.StartsWith("AQAAAA") && k.Sifre.Length>=80)){
            var admin=new Kullanici{Ad="Sistem",Soyad="Yöneticisi",Rol="Admin",Email="admin@oto.local"};
            if(Rows<Kullanici>().Any(k=>k.Email==admin.Email))throw new InvalidOperationException("admin@oto.local adresi kullanımda.");
            pass=Convert.ToHexString(RandomNumberGenerator.GetBytes(10));
            admin.Sifre=hasher.HashPassword(admin,pass);
            Add(admin);
        }
        if(Dirty)Save();
        tx?.Commit();

        Console.WriteLine("Depolama: "+config["Storage"]); return pass;
    }
}

