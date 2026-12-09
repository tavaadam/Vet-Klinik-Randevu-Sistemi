using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;

    public VeterinerController(IVeterinerServisi veterinerServisi)
    {
        _veterinerServisi = veterinerServisi;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var hekimler = _veterinerServisi.HepsiniGetir();
        return View(hekimler);
    }

    [HttpGet]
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

    [HttpGet]
    public IActionResult Ara([FromQuery] string? uzmanlik)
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

    [HttpGet]
    public IActionResult Ekle()
    {
        var varsayilanModel = new VeterinerEkleViewModel
        {
            CalismaSaatleri = "09:00 - 17:30",
            DeneyimYili = 1,
            BugunMusaitMi = true
        };
        return View(varsayilanModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(VeterinerEkleViewModel girdi)
    {
        if (!ModelState.IsValid ||
            string.IsNullOrWhiteSpace(girdi.AdSoyad) ||
            string.IsNullOrWhiteSpace(girdi.Uzmanlik) ||
            girdi.DeneyimYili < 0)
        {
            ViewBag.HataMesaji = "Lütfen hekim bilgilerini ve deneyim yılını eksiksiz giriniz.";
            return View(girdi);
        }

        var yeniHekim = new Veteriner
        {
            AdSoyad = girdi.AdSoyad.Trim(),
            Uzmanlik = girdi.Uzmanlik.Trim(),
            CalismaSaatleri = string.IsNullOrWhiteSpace(girdi.CalismaSaatleri)
                ? "09:00 - 17:00"
                : girdi.CalismaSaatleri.Trim(),
            DeneyimYili = girdi.DeneyimYili,
            BugunMusaitMi = girdi.BugunMusaitMi
        };

        _veterinerServisi.Ekle(yeniHekim);

        TempData["BasariMesaji"] = $"{yeniHekim.AdSoyad} hekim kadrosuna eklendi.";
        return RedirectToAction("Index");
    }
}
