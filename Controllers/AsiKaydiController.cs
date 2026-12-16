using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

[Authorize]
public class AsiKaydiController : Controller
{
    private readonly IAsiKaydiServisi _asiKaydiServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;

    public AsiKaydiController(IAsiKaydiServisi asiKaydiServisi, IEvcilHayvanServisi evcilHayvanServisi)
    {
        _asiKaydiServisi = asiKaydiServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
    }

    private bool PersonelMi() => User.IsInRole("Admin") || User.IsInRole("Veteriner");
    private string? AktifKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int? hayvanId)
    {
        var kullaniciId = AktifKullaniciId();
        var hayvanSorgu = _evcilHayvanServisi.Sorgula();
        if (!PersonelMi())
            hayvanSorgu = hayvanSorgu.Where(h => h.SahipKullaniciId == kullaniciId);

        var hayvanlar = await hayvanSorgu.OrderBy(h => h.Ad).ToListAsync();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", hayvanId);

        var asiSorgu = _asiKaydiServisi.Sorgula();
        if (!PersonelMi())
            asiSorgu = asiSorgu.Where(a => a.EvcilHayvan != null && a.EvcilHayvan.SahipKullaniciId == kullaniciId);

        if (hayvanId.HasValue && hayvanId.Value > 0)
        {
            var seciliHayvan = await _evcilHayvanServisi.IdIleGetirAsync(hayvanId.Value);
            if (seciliHayvan == null) return NotFound();
            if (!PersonelMi() && seciliHayvan.SahipKullaniciId != kullaniciId) return Forbid();

            ViewData["SeciliHayvanAdi"] = seciliHayvan.Ad;
            asiSorgu = asiSorgu.Where(a => a.EvcilHayvanId == hayvanId.Value);
        }

        return View(await asiSorgu.OrderBy(a => a.SonrakiDozTarihi).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null) return NotFound();
        if (!PersonelMi() && kayit.EvcilHayvan?.SahipKullaniciId != AktifKullaniciId()) return Forbid();

        return View(kayit);
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpGet]
    public async Task<IActionResult> Ekle([FromQuery] int? hayvanId)
    {
        await HayvanSecenekleriniYukleAsync(hayvanId);
        return View(new AsiKaydiEkleViewModel { EvcilHayvanId = hayvanId });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AsiKaydiEkleViewModel girdi)
    {
        EvcilHayvan? hayvan = girdi.EvcilHayvanId.HasValue
            ? await _evcilHayvanServisi.IdIleGetirAsync(girdi.EvcilHayvanId.Value)
            : null;

        if (girdi.EvcilHayvanId.HasValue && hayvan == null)
            ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.EvcilHayvanId), "Seçilen evcil hayvan bulunamadı.");

        if (!ModelState.IsValid)
        {
            await HayvanSecenekleriniYukleAsync(girdi.EvcilHayvanId);
            return View(girdi);
        }

        var yeniKayit = new AsiKaydi
        {
            EvcilHayvanId = hayvan!.Id,
            AsiAdi = girdi.AsiAdi!.Trim(),
            YapildigiTarih = girdi.YapildigiTarih!.Value,
            SonrakiDozTarihi = girdi.SonrakiDozTarihi!.Value,
            Notlar = string.IsNullOrWhiteSpace(girdi.Notlar) ? null : girdi.Notlar.Trim()
        };

        await _asiKaydiServisi.EkleAsync(yeniKayit);
        TempData["BasariMesaji"] = $"{hayvan.Ad} için '{yeniKayit.AsiAdi}' kaydı eklendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = hayvan.Id });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null) return NotFound();

        ViewData["AsiKaydiId"] = kayit.Id;
        await HayvanSecenekleriniYukleAsync(kayit.EvcilHayvanId);
        return View(new AsiKaydiEkleViewModel
        {
            EvcilHayvanId = kayit.EvcilHayvanId,
            AsiAdi = kayit.AsiAdi,
            YapildigiTarih = kayit.YapildigiTarih,
            SonrakiDozTarihi = kayit.SonrakiDozTarihi,
            Notlar = kayit.Notlar
        });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiKaydiEkleViewModel girdi)
    {
        if (await _asiKaydiServisi.IdIleGetirAsync(id) == null) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewData["AsiKaydiId"] = id;
            await HayvanSecenekleriniYukleAsync(girdi.EvcilHayvanId);
            return View(girdi);
        }

        await _asiKaydiServisi.GuncelleAsync(id, girdi);
        TempData["BasariMesaji"] = "Aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = girdi.EvcilHayvanId });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null) return NotFound();

        return View(kayit);
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id);
        if (kayit == null) return NotFound();

        await _asiKaydiServisi.SilAsync(id);
        TempData["BasariMesaji"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Index), new { hayvanId = kayit.EvcilHayvanId });
    }

    private async Task HayvanSecenekleriniYukleAsync(int? seciliId = null)
    {
        var hayvanlar = await _evcilHayvanServisi.HepsiniGetirAsync();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", seciliId);
    }
}