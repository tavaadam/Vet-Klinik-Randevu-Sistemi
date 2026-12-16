using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class VeterinerController : Controller
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;

    public VeterinerController(IVeterinerServisi veterinerServisi, IHizmetServisi hizmetServisi)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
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
        if (id == null || id <= 0) return NotFound();

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
        if (hekim == null) return NotFound();

        return View(hekim);
    }

    [HttpGet]
    public async Task<IActionResult> Ara([FromQuery] string? uzmanlik)
    {
        ViewData["ArananUzmanlik"] = uzmanlik;
        var hekimler = await _veterinerServisi.HepsiniGetirAsync();

        if (string.IsNullOrWhiteSpace(uzmanlik))
            return View(hekimler);

        var sonuclar = hekimler
            .Where(v => v.Uzmanlik.Contains(uzmanlik.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(v => v.AdSoyad)
            .ToList();

        return View(sonuclar);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        ViewBag.TumHizmetler = await _hizmetServisi.HepsiniGetirAsync();
        return View(new VeterinerEkleViewModel
        {
            CalismaSaatleri = "09:00 - 17:30",
            DeneyimYili = 1,
            BugunMusaitMi = true
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerEkleViewModel girdi)
    {
        if (!string.IsNullOrWhiteSpace(girdi.Eposta))
        {
            var aranan = girdi.Eposta.Trim().ToLowerInvariant();
            if (await _veterinerServisi.Sorgula().AnyAsync(v => v.Eposta.ToLower() == aranan))
                ModelState.AddModelError(nameof(VeterinerEkleViewModel.Eposta), "Bu e-posta ile kayıtlı bir hekim zaten var.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.TumHizmetler = await _hizmetServisi.HepsiniGetirAsync();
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
        await _veterinerServisi.HizmetleriGuncelleAsync(yeniHekim.Id, girdi.SeciliHizmetIdleri);

        TempData["BasariMesaji"] = $"{yeniHekim.AdSoyad} hekim kadrosuna eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
        if (hekim == null) return NotFound();

        ViewData["VeterinerId"] = hekim.Id;
        ViewBag.TumHizmetler = await _hizmetServisi.HepsiniGetirAsync();

        return View(new VeterinerEkleViewModel
        {
            AdSoyad = hekim.AdSoyad,
            Uzmanlik = hekim.Uzmanlik,
            Eposta = hekim.Eposta,
            EpostaTekrar = hekim.Eposta,
            CalismaSaatleri = hekim.CalismaSaatleri,
            DeneyimYili = hekim.DeneyimYili,
            BugunMusaitMi = hekim.BugunMusaitMi,
            SeciliHizmetIdleri = hekim.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList()
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, VeterinerEkleViewModel girdi)
    {
        if (await _veterinerServisi.IdIleGetirAsync(id) == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["VeterinerId"] = id;
            ViewBag.TumHizmetler = await _hizmetServisi.HepsiniGetirAsync();
            return View(girdi);
        }

        await _veterinerServisi.GuncelleAsync(id, girdi);
        await _veterinerServisi.HizmetleriGuncelleAsync(id, girdi.SeciliHizmetIdleri);

        TempData["BasariMesaji"] = $"{girdi.AdSoyad!.Trim()} bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var hekim = await _veterinerServisi.IdIleGetirAsync(id.Value);
        if (hekim == null) return NotFound();

        return View(hekim);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hekim = await _veterinerServisi.IdIleGetirAsync(id);
        if (hekim == null) return NotFound();

        await _veterinerServisi.SilAsync(id);
        TempData["BasariMesaji"] = $"{hekim.AdSoyad} kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}