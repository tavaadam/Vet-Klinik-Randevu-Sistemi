using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class OturumController : Controller
{
    private const string RolAnahtari = "AktifRol";
    private readonly IHizmetServisi _hizmetServisi;

    public OturumController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Hafta 11 Identity eklenene kadar aktif rol bilgisi Cookie'de degil, sunucudaki Session'da tutulur
        ViewData["AktifRol"] = HttpContext.Session.GetString(RolAnahtari) ?? "Uye";
        ViewData["SepetGoruntulemeSayisi"] = HttpContext.Session.GetInt32("SepetGoruntulemeSayisi") ?? 0;

        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti") ?? new List<SepetSatiri>();
        ViewData["SepetKalemSayisi"] = sepet.Sum(s => s.Adet);

        if (int.TryParse(Request.Cookies["SonIncelenenHizmet"], out var sonId))
        {
            ViewData["SonHizmetAdi"] = _hizmetServisi.IdIleGetir(sonId)?.Ad;
        }

        ViewData["SeciliTema"] = Request.Cookies["Tema"] == "koyu" ? "Koyu Tema" : "Açık Tema";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RolDegistir(string? yeniRol)
    {
        var gecerliRol = string.Equals(yeniRol, "Veteriner", StringComparison.OrdinalIgnoreCase)
            ? "Veteriner"
            : "Uye";

        HttpContext.Session.SetString(RolAnahtari, gecerliRol);
        TempData["BasariMesaji"] = $"Aktif oturum rolü sunucu tarafında (Session) '{gecerliRol}' olarak güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult OturumuSifirla()
    {
        HttpContext.Session.Clear();
        TempData["BasariMesaji"] = "Sunucu oturumu (Session) sıfırlandı.";
        return RedirectToAction(nameof(Index));
    }
}
