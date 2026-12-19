global using OtoEkspertizRandevuSistemi.Models;
global using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using System.Globalization;

var test = args.Contains("--self-test");
var builder = WebApplication.CreateBuilder(args.Where(a => a != "--self-test").ToArray());
var pipe = "iz-" + Guid.NewGuid().ToString("N");
if (test)
{
    builder.Configuration["Storage"] = "Local";
    builder.Configuration["DataDir"] = Path.Combine(Path.GetTempPath(), pipe);
    builder.Services.AddSingleton<Microsoft.AspNetCore.Hosting.Server.IServer, TestServer>();
}
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
var dir = Directory.CreateDirectory(builder.Configuration["DataDir"] ??
    Path.Combine(builder.Environment.ContentRootPath, "Data"));
using var localLock = builder.Configuration["Storage"] == "Local"
    ? new FileStream(Path.Combine(dir.FullName, "instance.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)
    : null;
builder.Services.AddSingleton(dir);
builder.Services.AddDataProtection().PersistKeysToFileSystem(dir.CreateSubdirectory("keys"))
    .SetApplicationName("OtoEkspertiz-" + builder.Configuration["Storage"]);
builder.Services.AddDbContext<OtoEkspertizDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Store>();
builder.Services.AddSingleton<PasswordHasher<Kullanici>>();
builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAuthentication("Oturum").AddCookie("Oturum", o =>
{
    o.LoginPath = "/Home/Giris";
    o.AccessDeniedPath = "/Home/Panel";
    o.Cookie.Name = "Ekspertiz.Oturum";
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.ExpireTimeSpan = TimeSpan.FromHours(4);
});
builder.Services.AddAuthorization();
var app = builder.Build();
string? initialPassword;
using (var scope = app.Services.CreateScope())
{
    var s = scope.ServiceProvider.GetRequiredService<Store>();
    initialPassword = s.Initialize(scope.ServiceProvider.GetRequiredService<PasswordHasher<Kullanici>>());
}
app.UseExceptionHandler(err => err.Run(async ctx =>
{
    ctx.Response.StatusCode = 500;
    ctx.Response.ContentType = "text/plain; charset=utf-8";
    await ctx.Response.WriteAsync("İşlem tamamlanamadı. Bilgileri kontrol edip tekrar deneyin.");
}));
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();

var gate = new SemaphoreSlim(1);
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers.CacheControl = "no-cache, no-store";
    ctx.Response.Headers.Pragma = "no-cache";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    var s = ctx.RequestServices.GetRequiredService<Store>();
    if (s.Local) await gate.WaitAsync(ctx.RequestAborted);
    try
    {
        using var tx = s.Begin(HttpMethods.IsPost(ctx.Request.Method));
        if (ctx.User.Identity?.IsAuthenticated == true)
        {
            var id = int.Parse(ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var u = s.Rows<Kullanici>().SingleOrDefault(k => k.KullaniciId == id);
            if (u == null || !ctx.User.IsInRole(u.Rol) || ctx.User.FindFirst("stamp")?.Value != OtoEkspertizRandevuSistemi.Controllers.HomeController.Stamp(u))
            {
                await Microsoft.AspNetCore.Authentication.AuthenticationHttpContextExtensions.SignOutAsync(ctx, "Oturum");
                ctx.Response.Redirect("/Home/Giris");
                return;
            }
        }
        await next();
        if (ctx.Response.StatusCode is >= 200 and < 400 && s.Dirty)
        {
            s.Save();
            tx?.Commit();
        }
    }
    finally { if (s.Local) gate.Release(); }
});
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
if (test)
{
    await app.StartAsync();
    try { await Smoke.Run((TestServer)app.Services.GetRequiredService<Microsoft.AspNetCore.Hosting.Server.IServer>(), initialPassword!); }
    finally { await app.StopAsync(); }
}
else
{
    if (initialPassword != null) Console.WriteLine("admin@oto.local / " + initialPassword + "   (Hesabım bölümünden değiştirin)");
    app.Lifetime.ApplicationStarted.Register(() => Console.WriteLine("Adres: " + string.Join(", ", app.Urls)));
    app.Run();
}





