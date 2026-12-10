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
    public IActionResult Index([FromQuery] int? hayvanId)
    {
        var hayvanlar = _evcilHayvanServisi.HepsiniGetir();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", hayvanId);

        if (hayvanId.HasValue && hayvanId.Value > 0)
        {
            var seciliHayvan = _evcilHayvanServisi.IdIleGetir(hayvanId.Value);
            ViewData["SeciliHayvanAdi"] = seciliHayvan?.Ad;
            return View(_asiKaydiServisi.HayvanaGoreGetir(hayvanId.Value));
        }

        return View(_asiKaydiServisi.HepsiniGetir());
    }

    [HttpGet]
    public IActionResult Ekle([FromQuery] int? hayvanId)
    {
        HayvanSecenekleriniYukle(hayvanId);

        var model = new AsiKaydiEkleViewModel();
        if (hayvanId.HasValue && hayvanId.Value > 0)
        {
            model.EvcilHayvanId = hayvanId.Value;
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(AsiKaydiEkleViewModel girdi)
    {
        EvcilHayvan? hayvan = null;
        if (girdi.EvcilHayvanId.HasValue)
        {
            hayvan = _evcilHayvanServisi.IdIleGetir(girdi.EvcilHayvanId.Value);
            if (hayvan == null)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.EvcilHayvanId), "Seçilen evcil hayvan sistemde bulunamadı.");
            }
        }

        if (hayvan != null && !string.IsNullOrWhiteSpace(girdi.AsiAdi) && girdi.YapildigiTarih.HasValue)
        {
            var ayniAsiVar = _asiKaydiServisi.HayvanaGoreGetir(hayvan.Id).Any(a =>
                string.Equals(a.AsiAdi, girdi.AsiAdi.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                a.YapildigiTarih.Date == girdi.YapildigiTarih.Value.Date);

            if (ayniAsiVar)
            {
                ModelState.AddModelError(nameof(AsiKaydiEkleViewModel.AsiAdi), "Bu evcil hayvan için aynı tarihte bu aşı kaydı zaten girilmiş.");
            }
        }

        if (!ModelState.IsValid)
        {
            HayvanSecenekleriniYukle(girdi.EvcilHayvanId);
            return View(girdi);
        }

        var yeniKayit = new AsiKaydi
        {
            EvcilHayvanId = hayvan!.Id,
            EvcilHayvanAdi = hayvan.Ad,
            AsiAdi = girdi.AsiAdi!.Trim(),
            YapildigiTarih = girdi.YapildigiTarih!.Value,
            SonrakiDozTarihi = girdi.SonrakiDozTarihi!.Value,
            Notlar = string.IsNullOrWhiteSpace(girdi.Notlar) ? null : girdi.Notlar.Trim()
        };

        _asiKaydiServisi.Ekle(yeniKayit);

        TempData["BasariMesaji"] = $"{hayvan.Ad} için '{yeniKayit.AsiAdi}' kaydı eklendi.";
        return RedirectToAction(nameof(Index), new { hayvanId = hayvan.Id });
    }

    private void HayvanSecenekleriniYukle(int? seciliId = null)
    {
        var hayvanlar = _evcilHayvanServisi.HepsiniGetir();
        ViewBag.HayvanListesi = new SelectList(hayvanlar, "Id", "Ad", seciliId);
    }
}
