using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class AsiKaydiController : Controller
{
    private readonly IAsiKaydiServisi _asiKaydiServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;

    public AsiKaydiController(IAsiKaydiServisi asiKaydiServisi, IEvcilHayvanServisi evcilHayvanServisi)
    {
        _asiKaydiServisi = asiKaydiServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] int? hayvanId)
    {
        var hayvanlar = await _evcilHayvanServisi.HepsiniGetirAsync();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", hayvanId);

        if (hayvanId.HasValue && hayvanId.Value > 0)
        {
            var seciliHayvan = await _evcilHayvanServisi.IdIleGetirAsync(hayvanId.Value);
            ViewData["SeciliHayvanAdi"] = seciliHayvan?.Ad;
            return View(await _asiKaydiServisi.HayvanaGoreGetirAsync(hayvanId.Value));
        }

        return View(await _asiKaydiServisi.HepsiniGetirAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null)
        {
            return NotFound();
        }

        return View(kayit);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle([FromQuery] int? hayvanId)
    {
        await HayvanSecenekleriniYukleAsync(hayvanId);

        var model = new AsiKaydiEkleViewModel();
        if (hayvanId.HasValue && hayvanId.Value > 0)
        {
            model.EvcilHayvanId = hayvanId.Value;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(AsiKaydiEkleViewModel girdi)
    {
        EvcilHayvan? hayvan = null;
        if (girdi.EvcilHayvanId.HasValue)
        {
            hayvan = await _evcilHayvanServisi.IdIleGetirAsync(girdi.EvcilHayvanId.Value);
            if (hayvan == null)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.EvcilHayvanId), "Seçilen evcil hayvan sistemde bulunamadı.");
            }
        }

        if (hayvan != null && !string.IsNullOrWhiteSpace(girdi.AsiAdi) && girdi.YapildigiTarih.HasValue)
        {
            var hayvanAsilari = await _asiKaydiServisi.HayvanaGoreGetirAsync(hayvan.Id);
            var ayniAsiVar = hayvanAsilari.Any(a =>
                string.Equals(a.AsiAdi, girdi.AsiAdi.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                a.YapildigiTarih.Date == girdi.YapildigiTarih.Value.Date);

            if (ayniAsiVar)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.AsiAdi), "Bu evcil hayvan için aynı tarihte bu aşı kaydı zaten girilmiş.");
            }
        }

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

        TempData["BasariMesaji"] = $"{hayvan.Ad} için '{yeniKayit.AsiAdi}' kaydı veritabanına eklendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = hayvan.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null)
        {
            return NotFound();
        }

        var vm = new AsiKaydiEkleViewModel
        {
            EvcilHayvanId = kayit.EvcilHayvanId,
            AsiAdi = kayit.AsiAdi,
            YapildigiTarih = kayit.YapildigiTarih,
            SonrakiDozTarihi = kayit.SonrakiDozTarihi,
            Notlar = kayit.Notlar
        };

        ViewData["AsiKaydiId"] = kayit.Id;
        await HayvanSecenekleriniYukleAsync(kayit.EvcilHayvanId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, AsiKaydiEkleViewModel girdi)
    {
        if (await _asiKaydiServisi.IdIleGetirAsync(id) == null)
        {
            return NotFound();
        }

        EvcilHayvan? hayvan = null;
        if (girdi.EvcilHayvanId.HasValue)
        {
            hayvan = await _evcilHayvanServisi.IdIleGetirAsync(girdi.EvcilHayvanId.Value);
            if (hayvan == null)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.EvcilHayvanId), "Seçilen evcil hayvan sistemde bulunamadı.");
            }
        }

        if (hayvan != null && !string.IsNullOrWhiteSpace(girdi.AsiAdi) && girdi.YapildigiTarih.HasValue)
        {
            var hayvanAsilari = await _asiKaydiServisi.HayvanaGoreGetirAsync(hayvan.Id);
            var ayniAsiVar = hayvanAsilari.Any(a =>
                a.Id != id &&
                string.Equals(a.AsiAdi, girdi.AsiAdi.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                a.YapildigiTarih.Date == girdi.YapildigiTarih.Value.Date);

            if (ayniAsiVar)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.AsiAdi), "Bu evcil hayvan için aynı tarihte başka bir aşı kaydı zaten girilmiş.");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewData["AsiKaydiId"] = id;
            await HayvanSecenekleriniYukleAsync(girdi.EvcilHayvanId);
            return View(girdi);
        }

        await _asiKaydiServisi.GuncelleAsync(id, girdi);

        TempData["BasariMesaji"] = $"'{girdi.AsiAdi!.Trim()}' aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = hayvan!.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id.Value);
        if (kayit == null)
        {
            return NotFound();
        }

        return View(kayit);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var kayit = await _asiKaydiServisi.IdIleGetirAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        var hayvanId = kayit.EvcilHayvanId;
        var asiAdi = kayit.AsiAdi;
        await _asiKaydiServisi.SilAsync(id);

        TempData["BasariMesaji"] = $"'{asiAdi}' aşı kaydı veritabanından silindi.";
        return RedirectToAction(nameof(Index), new { hayvanId });
    }

    private async Task HayvanSecenekleriniYukleAsync(int? seciliId = null)
    {
        var hayvanlar = await _evcilHayvanServisi.HepsiniGetirAsync();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", seciliId);
    }
}
