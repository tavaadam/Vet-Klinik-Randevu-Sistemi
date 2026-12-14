using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public async Task<IActionResult> Index([FromQuery] string? sirala)
    {
        IQueryable<Veteriner> sorgu = _veterinerServisi.Sorgula();

        sorgu = sirala switch
        {
            "deneyim" => sorgu.OrderByDescending(v => v.DeneyimYili).ThenBy(v => v.AdSoyad),
            _ => sorgu.OrderBy(v => v.AdSoyad)
        };

        ViewData["Sirala"] = sirala;
        return View(await sorgu.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    [HttpGet]
    public async Task<IActionResult> Ara([FromQuery] string? uzmanlik)
    {
        ViewData["ArananUzmanlik"] = uzmanlik;

        var hekimler = await _veterinerServisi.HepsiniGetirAsync();
        if (string.IsNullOrWhiteSpace(uzmanlik))
        {
            return View(hekimler);
        }

        var sonuclar = hekimler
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
    public async Task<IActionResult> Ekle(VeterinerEkleViewModel girdi)
    {
        if (!string.IsNullOrWhiteSpace(girdi.Eposta))
        {
            var arananEposta = girdi.Eposta.Trim().ToLowerInvariant();
            var epostaVar = await _veterinerServisi.Sorgula()
                .AnyAsync(v => v.Eposta.ToLower() == arananEposta);

            if (epostaVar)
            {
                ModelState.AddModelError(nameof(VeterinerEkleViewModel.Eposta), "Bu e-posta adresiyle kayıtlı bir veteriner hekim zaten bulunmaktadır.");
            }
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

        await _veterinerServisi.EkleAsync(yeniHekim);

        TempData["BasariMesaji"] = $"{yeniHekim.AdSoyad} hekim kadrosuna eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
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
    public async Task<IActionResult> Duzenle(int id, VeterinerEkleViewModel girdi)
    {
        if (await _veterinerServisi.IdIleGetirAsync(id) == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(girdi.Eposta))
        {
            var arananEposta = girdi.Eposta.Trim().ToLowerInvariant();
            var epostaVar = await _veterinerServisi.Sorgula()
                .AnyAsync(v => v.Id != id && v.Eposta.ToLower() == arananEposta);

            if (epostaVar)
            {
                ModelState.AddModelError(nameof(VeterinerEkleViewModel.Eposta), "Bu e-posta adresi başka bir veteriner hekim tarafından kullanılmaktadır.");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewData["VeterinerId"] = id;
            return View(girdi);
        }

        await _veterinerServisi.GuncelleAsync(id, girdi);

        TempData["BasariMesaji"] = $"{girdi.AdSoyad!.Trim()} bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
        if (hekim == null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hekim = await _veterinerServisi.IdIleGetirAsync(id);
        if (hekim == null)
        {
            return NotFound();
        }

        var silinenAd = hekim.AdSoyad;
        await _veterinerServisi.SilAsync(id);

        TempData["BasariMesaji"] = $"{silinenAd} kaydı veritabanından silindi.";
        return RedirectToAction(nameof(Index));
    }
}
