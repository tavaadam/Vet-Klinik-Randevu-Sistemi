using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class KategoriController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;

    public KategoriController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var satirlar = await _hizmetServisi.KategoriOzetiGetirAsync();
        return View(satirlar);
    }
}
