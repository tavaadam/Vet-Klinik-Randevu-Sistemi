using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<VetKlinikContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("VetKlinik"))
           .ConfigureWarnings(uyari => uyari.Ignore(RelationalEventId.PendingModelChangesWarning)));

builder.Services.AddIdentity<UygulamaKullanici, IdentityRole>(ayar =>
{
    ayar.Password.RequiredLength = 3;
    ayar.Password.RequireDigit = false;
    ayar.Password.RequireLowercase = false;
    ayar.Password.RequireUppercase = false;
    ayar.Password.RequireNonAlphanumeric = false;
    ayar.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<VetKlinikContext>();

builder.Services.ConfigureApplicationCookie(ayar =>
{
    ayar.LoginPath = "/Hesap/Giris";
    ayar.AccessDeniedPath = "/Hesap/Yetkisiz";
});

builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IAsiKaydiServisi, AsiKaydiServisi>();
builder.Services.AddScoped<IRandevuServisi, RandevuServisi>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var servisler = scope.ServiceProvider;
    var db = servisler.GetRequiredService<VetKlinikContext>();
    var rolYoneticisi = servisler.GetRequiredService<RoleManager<IdentityRole>>();
    var kullaniciYoneticisi = servisler.GetRequiredService<UserManager<UygulamaKullanici>>();

    await db.Database.MigrateAsync();

    string[] roller = { "Admin", "Veteriner", "Uye" };
    foreach (var rol in roller)
    {
        if (!await rolYoneticisi.RoleExistsAsync(rol))
            await rolYoneticisi.CreateAsync(new IdentityRole(rol));
    }

    async Task<UygulamaKullanici> HesapOlustur(string eposta, string sifre, string adSoyad, string rol)
    {
        var mevcut = await kullaniciYoneticisi.FindByEmailAsync(eposta);
        if (mevcut != null) return mevcut;

        var yeni = new UygulamaKullanici { UserName = eposta, Email = eposta, AdSoyad = adSoyad };
        if ((await kullaniciYoneticisi.CreateAsync(yeni, sifre)).Succeeded)
            await kullaniciYoneticisi.AddToRoleAsync(yeni, rol);
        return yeni;
    }

    await HesapOlustur("b241200005@sakarya.edu.tr", "sau", "Ömer Faruk Arda", "Admin");
    await HesapOlustur("ahmet.yilmaz@pativeteriner.com", "vet123", "Dr. Ahmet Yılmaz", "Veteriner");
    await HesapOlustur("zeynep.kaya@pativeteriner.com", "vet123", "Dr. Zeynep Kaya", "Veteriner");
    await HesapOlustur("murat.demir@pativeteriner.com", "vet123", "Dr. Murat Demir", "Veteriner");

    var ayse = await HesapOlustur("ayse.demir@ornek.com", "uye123", "Ayşe Demir", "Uye");
    var mehmet = await HesapOlustur("mehmet.celik@ornek.com", "uye123", "Mehmet Çelik", "Uye");

    var sahipsizHayvanlar = await db.EvcilHayvanlar.Where(h => h.SahipKullaniciId == null).ToListAsync();
    foreach (var h in sahipsizHayvanlar)
    {
        if (h.SahipAdSoyad == "Ayşe Demir") h.SahipKullaniciId = ayse.Id;
        else if (h.SahipAdSoyad == "Mehmet Çelik") h.SahipKullaniciId = mehmet.Id;
    }

    if (!await db.Randevular.AnyAsync())
    {
        var yarin = DateTime.Today.AddDays(1);
        db.Randevular.AddRange(
            new Randevu
            {
                EvcilHayvanId = 1,
                VeterinerId = 2,
                HizmetId = 1,
                RandevuTarihi = DateTime.Today.AddDays(-2).AddHours(10),
                SureDakika = 30,
                Ucret = 750m,
                Durum = RandevuDurumu.Tamamlandi,
                SikayetNotu = "Rutin sağlık kontrolü",
                MuayeneNotu = "Genel muayene bulguları normal, kilo takibi dengeli."
            },
            new Randevu
            {
                EvcilHayvanId = 2,
                VeterinerId = 1,
                HizmetId = 4,
                RandevuTarihi = yarin.AddHours(11),
                SureDakika = 45,
                Ucret = 2000m,
                Durum = RandevuDurumu.Onaylandi,
                SikayetNotu = "Diş taşı kontrolü"
            },
            new Randevu
            {
                EvcilHayvanId = 4,
                VeterinerId = 1,
                HizmetId = 1,
                RandevuTarihi = yarin.AddHours(14),
                SureDakika = 30,
                Ucret = 750m,
                Durum = RandevuDurumu.Bekliyor,
                SikayetNotu = "İştahsızlık şikayeti"
            }
        );
    }

    await db.SaveChangesAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

var turkceKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkceKultur),
    SupportedCultures = new List<CultureInfo> { turkceKultur },
    SupportedUICultures = new List<CultureInfo> { turkceKultur }
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}")
    .WithStaticAssets();

app.Run();