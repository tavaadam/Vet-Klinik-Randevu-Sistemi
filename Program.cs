using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

// Servis ve DbContext kayitlari (Scoped)
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<VetKlinikContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("VetKlinik")));

builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IAsiKaydiServisi, AsiKaydiServisi>();

// Session servis kaydi
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();

// Ilk calistirmada veritabani yoksa bekleyen migration'lari uygula
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VetKlinikContext>();
    db.Database.Migrate();
}

// HTTP istek hatti (Middleware Pipeline)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Gelen istekleri ve donen durum kodunu konsola yazdiran basit middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"-> {context.Request.Method} {context.Request.Path}");
    await next();
    Console.WriteLine($"<- {context.Response.StatusCode}");
});

app.UseHttpsRedirection();

// Sayi ve tarih baglamada istemci ile sunucunun ayni dili (tr-TR) kullanmasi icin kultur ayari
var turkceKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkceKultur),
    SupportedCultures = new List<CultureInfo> { turkceKultur },
    SupportedUICultures = new List<CultureInfo> { turkceKultur }
});

app.UseRouting();

app.UseAuthorization();

app.UseSession();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}")
    .WithStaticAssets();

app.Run();
