using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;

    public HizmetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public IActionResult Index()
    {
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

        return View(hizmet);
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
    public IActionResult Ekle(HizmetEkleViewModel girdi)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(girdi.Ad) || girdi.SureDakika <= 0 || girdi.Ucret < 0)
        {
            ViewBag.HataMesaji = "Lütfen hizmet adını, süresini ve ücretini geçerli değerlerle doldurunuz.";
            ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda kaydedilir.";
            return View(girdi);
        }

        var yeniHizmet = new Hizmet
        {
            Ad = girdi.Ad.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
                ? "Klinik standart hizmet uygulaması."
                : girdi.Aciklama.Trim(),
            SureDakika = girdi.SureDakika,
            Ucret = girdi.Ucret,
            AktifMi = true // Sunucu tarafinda belirlenir (Over-posting onlemi)
        };

        _hizmetServisi.Ekle(yeniHizmet);

        // PRG (Post-Redirect-Get) sonrasi mesaj tasimak icin TempData kullanilir
        TempData["BasariMesaji"] = $"'{yeniHizmet.Ad}' hizmeti başarıyla eklendi.";
        return RedirectToAction("Index");
    }
}
