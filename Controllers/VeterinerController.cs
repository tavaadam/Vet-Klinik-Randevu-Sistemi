using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;

    public VeterinerController(IVeterinerServisi veterinerServisi)
    {
        _veterinerServisi = veterinerServisi;
    }

    public IActionResult Index()
    {
        var hekimler = _veterinerServisi.HepsiniGetir();
        return View(hekimler);
    }

    public IActionResult Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hekim = _veterinerServisi.IdIleGetir(id.Value);
        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    public IActionResult Ara(string? uzmanlik)
    {
        ViewData["ArananUzmanlik"] = uzmanlik;

        if (string.IsNullOrWhiteSpace(uzmanlik))
        {
            return View(_veterinerServisi.HepsiniGetir());
        }

        var sonuclar = _veterinerServisi.HepsiniGetir()
            .Where(v => v.Uzmanlik.Contains(uzmanlik, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return View(sonuclar);
    }
}
