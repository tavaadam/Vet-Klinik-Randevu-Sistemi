using VetKlinikRandevuSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

// Servis kayitlari
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IHizmetServisi, HizmetServisi>();
builder.Services.AddScoped<IVeterinerServisi, VeterinerServisi>();
builder.Services.AddScoped<IEvcilHayvanServisi, EvcilHayvanServisi>();
builder.Services.AddScoped<IAsiKaydiServisi, AsiKaydiServisi>();

var app = builder.Build();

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
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}")
    .WithStaticAssets();

app.Run();
