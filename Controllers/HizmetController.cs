using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private const string SonHizmetCerezAdi = "SonIncelenenHizmet";
    private readonly IHizmetServisi _hizmetServisi;

    public HizmetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Cookie istemciden geldigi icin int.Parse yerine int.TryParse ile guvenli okunur
        if (int.TryParse(Request.Cookies[SonHizmetCerezAdi], out var sonHizmetId))
        {
            ViewData["SonIncelenenHizmet"] = _hizmetServisi.IdIleGetir(sonHizmetId);
        }

        var hizmetler = _hizmetServisi.HepsiniGetir();
        return View(hizmetler);
    }

    [HttpGet]
    public IActionResult Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = _hizmetServisi.IdIleGetir(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        // Son incelenen hizmet numarasini 30 gunluk kalici cookie olarak tarayiciya yazdir
        Response.Cookies.Append(SonHizmetCerezAdi, hizmet.Id.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax
        });

        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SonIncelenenTemizle()
    {
        Response.Cookies.Delete(SonHizmetCerezAdi);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Ara([FromQuery] string? kelime)
    {
        ViewData["ArananKelime"] = kelime;

        if (string.IsNullOrWhiteSpace(kelime))
        {
            return View(_hizmetServisi.HepsiniGetir());
        }

        var sonuclar = _hizmetServisi.HepsiniGetir()
            .Where(h => h.Ad.Contains(kelime, StringComparison.OrdinalIgnoreCase) ||
                        h.Aciklama.Contains(kelime, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return View(sonuclar);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda kaydedilir.";
        return View(new HizmetEkleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(HizmetEkleViewModel girdi)
    {
        if (!string.IsNullOrWhiteSpace(girdi.Ad) &&
            _hizmetServisi.HepsiniGetir().Any(h => string.Equals(h.Ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
        {
            ModelState.AddModelError(nameof(HizmetEkleViewModel.Ad), "Bu isimde bir klinik hizmeti zaten kayıtlıdır.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda kaydedilir.";
            return View(girdi);
        }

        var yeniHizmet = new Hizmet
        {
            Ad = girdi.Ad!.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
                ? "Klinik standart hizmet uygulaması."
                : girdi.Aciklama.Trim(),
            SureDakika = girdi.SureDakika!.Value,
            Ucret = girdi.Ucret!.Value,
            AktifMi = true
        };

        _hizmetServisi.Ekle(yeniHizmet);

        TempData["BasariMesaji"] = $"'{yeniHizmet.Ad}' hizmeti başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }
}
