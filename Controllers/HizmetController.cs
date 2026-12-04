using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;

    public HizmetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    public IActionResult Index()
    {
        var hizmetler = _hizmetServisi.HepsiniGetir();
        return View(hizmetler);
    }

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

    public IActionResult Ara(string? kelime)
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
}
