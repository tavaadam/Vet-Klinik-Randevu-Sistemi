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
    public IActionResult Index([FromQuery] string? sirala)
    {
        IEnumerable<Veteriner> sorgu = _veterinerServisi.HepsiniGetir();

        sorgu = sirala switch
        {
            "deneyim" => sorgu.OrderByDescending(v => v.DeneyimYili).ThenBy(v => v.AdSoyad),
            _ => sorgu.OrderBy(v => v.AdSoyad)
        };

        ViewData["Sirala"] = sirala;
        return View(sorgu.ToList());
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
            .Where(v => v.Uzmanlik.Contains(uzmanlik.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(v => v.AdSoyad)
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
        if (!string.IsNullOrWhiteSpace(girdi.Eposta) &&
            _veterinerServisi.HepsiniGetir().Any(v => string.Equals(v.Eposta, girdi.Eposta.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(VeterinerEkleViewModel.Eposta), "Bu e-posta adresiyle kayıtlı bir veteriner hekim zaten bulunmaktadır.");
        }

        if (!ModelState.IsValid)
        {
            return View(girdi);
        }

        var yeniHekim = new Veteriner
        {
            AdSoyad = girdi.AdSoyad!.Trim(),
            Uzmanlik = girdi.Uzmanlik!.Trim(),
            Eposta = girdi.Eposta!.Trim(),
            CalismaSaatleri = girdi.CalismaSaatleri!.Trim(),
            DeneyimYili = girdi.DeneyimYili!.Value,
            BugunMusaitMi = girdi.BugunMusaitMi
        };

        _veterinerServisi.Ekle(yeniHekim);

        TempData["BasariMesaji"] = $"{yeniHekim.AdSoyad} hekim kadrosuna eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Duzenle(int? id)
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

        var vm = new VeterinerEkleViewModel
        {
            AdSoyad = hekim.AdSoyad,
            Uzmanlik = hekim.Uzmanlik,
            Eposta = hekim.Eposta,
            EpostaTekrar = hekim.Eposta,
            CalismaSaatleri = hekim.CalismaSaatleri,
            DeneyimYili = hekim.DeneyimYili,
            BugunMusaitMi = hekim.BugunMusaitMi
        };

        ViewData["VeterinerId"] = hekim.Id;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, VeterinerEkleViewModel girdi)
    {
        if (_veterinerServisi.IdIleGetir(id) == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(girdi.Eposta) &&
            _veterinerServisi.HepsiniGetir().Any(v =>
                v.Id != id &&
                string.Equals(v.Eposta, girdi.Eposta.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(VeterinerEkleViewModel.Eposta), "Bu e-posta adresi başka bir veteriner hekim tarafından kullanılmaktadır.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["VeterinerId"] = id;
            return View(girdi);
        }

        _veterinerServisi.Guncelle(id, girdi);

        TempData["BasariMesaji"] = $"{girdi.AdSoyad!.Trim()} bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public IActionResult Sil(int? id)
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

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var hekim = _veterinerServisi.IdIleGetir(id);
        if (hekim == null)
        {
            return NotFound();
        }

        var silinenAd = hekim.AdSoyad;
        _veterinerServisi.Sil(id);

        TempData["BasariMesaji"] = $"{silinenAd} kaydı veritabanından silindi.";
        return RedirectToAction(nameof(Index));
    }
}
