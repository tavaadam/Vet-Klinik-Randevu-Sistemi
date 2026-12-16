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
public class RandevuController : Controller
{
    private static readonly string[] SaatSecenekleri =
    {
        "09:00", "09:30", "10:00", "10:30", "11:00", "11:30",
        "12:00", "12:30", "13:00", "13:30", "14:00", "14:30",
        "15:00", "15:30", "16:00", "16:30", "17:00", "17:30", "18:00"
    };

    private readonly IRandevuServisi _randevuServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IVeterinerServisi _veterinerServisi;

    public RandevuController(
        IRandevuServisi randevuServisi,
        IEvcilHayvanServisi evcilHayvanServisi,
        IHizmetServisi hizmetServisi,
        IVeterinerServisi veterinerServisi)
    {
        _randevuServisi = randevuServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
        _hizmetServisi = hizmetServisi;
        _veterinerServisi = veterinerServisi;
    }

    private string? AktifKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private string? AktifEposta() => User.Identity?.Name;

    private bool GoruntulemeYetkisiVarMi(Randevu r)
    {
        if (User.IsInRole("Admin")) return true;
        if (User.IsInRole("Veteriner"))
            return string.Equals(r.Veteriner?.Eposta, AktifEposta(), StringComparison.OrdinalIgnoreCase);
        return r.EvcilHayvan?.SahipKullaniciId == AktifKullaniciId();
    }

    private bool HekimIslemYetkisiVarMi(Randevu r)
    {
        if (User.IsInRole("Admin")) return true;
        return User.IsInRole("Veteriner") &&
               string.Equals(r.Veteriner?.Eposta, AktifEposta(), StringComparison.OrdinalIgnoreCase);
    }

    private bool SahipVeyaAdminMi(Randevu r)
    {
        if (User.IsInRole("Admin")) return true;
        return User.IsInRole("Uye") && r.EvcilHayvan?.SahipKullaniciId == AktifKullaniciId();
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] string? durum)
    {
        IQueryable<Randevu> sorgu = _randevuServisi.Sorgula();

        if (User.IsInRole("Veteriner") && !User.IsInRole("Admin"))
        {
            var eposta = (AktifEposta() ?? "").ToLower();
            sorgu = sorgu.Where(r => r.Veteriner != null && r.Veteriner.Eposta.ToLower() == eposta);
        }
        else if (!User.IsInRole("Admin"))
        {
            var kullaniciId = AktifKullaniciId();
            sorgu = sorgu.Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipKullaniciId == kullaniciId);
        }

        if (!string.IsNullOrWhiteSpace(durum))
            sorgu = sorgu.Where(r => r.Durum == durum);

        ViewData["SeciliDurum"] = durum;
        var liste = await sorgu.OrderByDescending(r => r.RandevuTarihi).ToListAsync();
        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var randevu = await _randevuServisi.IdIleGetirAsync(id.Value);
        if (randevu == null) return NotFound();
        if (!GoruntulemeYetkisiVarMi(randevu)) return Forbid();

        ViewBag.HekimIslemYetkisi = HekimIslemYetkisiVarMi(randevu);
        ViewBag.DuzenlemeYetkisi = User.IsInRole("Admin") ||
            (SahipVeyaAdminMi(randevu) && randevu.Durum == RandevuDurumu.Bekliyor);
        ViewBag.SilmeYetkisi = User.IsInRole("Admin") ||
            (SahipVeyaAdminMi(randevu) && randevu.Durum != RandevuDurumu.Tamamlandi);

        return View(randevu);
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpGet]
    public async Task<IActionResult> Ekle([FromQuery] int? hizmetId, [FromQuery] int? hayvanId, [FromQuery] int? veterinerId)
    {
        await FormListeleriniYukleAsync(hayvanId, hizmetId, veterinerId, "10:00");
        return View(new RandevuEkleViewModel
        {
            EvcilHayvanId = hayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Tarih = DateTime.Today.AddDays(1),
            Saat = "10:00"
        });
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(RandevuEkleViewModel girdi)
    {
        if (girdi.EvcilHayvanId.HasValue && !User.IsInRole("Admin"))
        {
            var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(girdi.EvcilHayvanId.Value);
            if (hayvan == null || hayvan.SahipKullaniciId != AktifKullaniciId())
                return Forbid();
        }

        DateTime birlesikTarih = DateTime.MinValue;
        if (girdi.Tarih.HasValue && !string.IsNullOrWhiteSpace(girdi.Saat) &&
            TimeSpan.TryParse(girdi.Saat, out var saatDegeri))
        {
            birlesikTarih = girdi.Tarih.Value.Date.Add(saatDegeri);
        }
        else if (ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(RandevuEkleViewModel.Saat), "Geçerli bir randevu saati seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            await FormListeleriniYukleAsync(girdi.EvcilHayvanId, girdi.HizmetId, girdi.VeterinerId, girdi.Saat);
            return View(girdi);
        }

        var sonuc = await _randevuServisi.OlusturAsync(
            girdi.EvcilHayvanId!.Value,
            girdi.HizmetId!.Value,
            girdi.VeterinerId!.Value,
            birlesikTarih,
            girdi.SikayetNotu);

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            await FormListeleriniYukleAsync(girdi.EvcilHayvanId, girdi.HizmetId, girdi.VeterinerId, girdi.Saat);
            return View(girdi);
        }

        TempData["BasariMesaji"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var randevu = await _randevuServisi.IdIleGetirAsync(id.Value);
        if (randevu == null) return NotFound();
        if (!SahipVeyaAdminMi(randevu)) return Forbid();

        if (!User.IsInRole("Admin") && randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["UyariMesaji"] = "Yalnızca 'Bekliyor' durumundaki randevular düzenlenebilir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        var saatMetni = randevu.RandevuTarihi.ToString("HH:mm");
        ViewData["RandevuId"] = randevu.Id;
        await FormListeleriniYukleAsync(randevu.EvcilHayvanId, randevu.HizmetId, randevu.VeterinerId, saatMetni);

        return View(new RandevuEkleViewModel
        {
            EvcilHayvanId = randevu.EvcilHayvanId,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,
            Tarih = randevu.RandevuTarihi.Date,
            Saat = saatMetni,
            SikayetNotu = randevu.SikayetNotu
        });
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, RandevuEkleViewModel girdi)
    {
        var mevcut = await _randevuServisi.IdIleGetirAsync(id);
        if (mevcut == null) return NotFound();
        if (!SahipVeyaAdminMi(mevcut)) return Forbid();
        if (!User.IsInRole("Admin") && mevcut.Durum != RandevuDurumu.Bekliyor) return Forbid();

        if (girdi.EvcilHayvanId.HasValue && !User.IsInRole("Admin"))
        {
            var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(girdi.EvcilHayvanId.Value);
            if (hayvan == null || hayvan.SahipKullaniciId != AktifKullaniciId())
                return Forbid();
        }

        DateTime birlesikTarih = DateTime.MinValue;
        if (girdi.Tarih.HasValue && !string.IsNullOrWhiteSpace(girdi.Saat) &&
            TimeSpan.TryParse(girdi.Saat, out var saatDegeri))
        {
            birlesikTarih = girdi.Tarih.Value.Date.Add(saatDegeri);
        }
        else if (ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(RandevuEkleViewModel.Saat), "Geçerli bir randevu saati seçiniz.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["RandevuId"] = id;
            await FormListeleriniYukleAsync(girdi.EvcilHayvanId, girdi.HizmetId, girdi.VeterinerId, girdi.Saat);
            return View(girdi);
        }

        var sonuc = await _randevuServisi.GuncelleAsync(
            id,
            girdi.EvcilHayvanId!.Value,
            girdi.HizmetId!.Value,
            girdi.VeterinerId!.Value,
            birlesikTarih,
            girdi.SikayetNotu);

        if (!sonuc.Basarili)
        {
            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            ViewData["RandevuId"] = id;
            await FormListeleriniYukleAsync(girdi.EvcilHayvanId, girdi.HizmetId, girdi.VeterinerId, girdi.Saat);
            return View(girdi);
        }

        TempData["BasariMesaji"] = sonuc.Mesaj;
        return RedirectToAction(nameof(Detay), new { id });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var randevu = await _randevuServisi.IdIleGetirAsync(id);
        if (randevu == null) return NotFound();
        if (!HekimIslemYetkisiVarMi(randevu)) return Forbid();

        await _randevuServisi.DurumGuncelleAsync(id, RandevuDurumu.Onaylandi);
        TempData["BasariMesaji"] = "Randevu onaylandı.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reddet(int id)
    {
        var randevu = await _randevuServisi.IdIleGetirAsync(id);
        if (randevu == null) return NotFound();
        if (!HekimIslemYetkisiVarMi(randevu)) return Forbid();

        await _randevuServisi.DurumGuncelleAsync(id, RandevuDurumu.Reddedildi);
        TempData["UyariMesaji"] = "Randevu reddedildi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MuayeneNotuKaydet(int id, string? muayeneNotu)
    {
        var randevu = await _randevuServisi.IdIleGetirAsync(id);
        if (randevu == null) return NotFound();
        if (!HekimIslemYetkisiVarMi(randevu)) return Forbid();

        if (string.IsNullOrWhiteSpace(muayeneNotu))
        {
            TempData["UyariMesaji"] = "Muayene notu boş bırakılamaz.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        await _randevuServisi.MuayeneNotuKaydetAsync(id, muayeneNotu);
        TempData["BasariMesaji"] = "Muayene notu kaydedildi ve randevu tamamlandı.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var randevu = await _randevuServisi.IdIleGetirAsync(id.Value);
        if (randevu == null) return NotFound();
        if (!SahipVeyaAdminMi(randevu)) return Forbid();
        if (!User.IsInRole("Admin") && randevu.Durum == RandevuDurumu.Tamamlandi) return Forbid();

        return View(randevu);
    }

    [Authorize(Roles = "Admin,Uye")]
    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var randevu = await _randevuServisi.IdIleGetirAsync(id);
        if (randevu == null) return NotFound();
        if (!SahipVeyaAdminMi(randevu)) return Forbid();
        if (!User.IsInRole("Admin") && randevu.Durum == RandevuDurumu.Tamamlandi) return Forbid();

        await _randevuServisi.SilAsync(id);
        TempData["BasariMesaji"] = "Randevu kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FormListeleriniYukleAsync(int? seciliHayvanId, int? seciliHizmetId, int? seciliVeterinerId, string? seciliSaat)
    {
        var hayvanSorgu = _evcilHayvanServisi.Sorgula();
        if (!User.IsInRole("Admin"))
        {
            var kullaniciId = AktifKullaniciId();
            hayvanSorgu = hayvanSorgu.Where(h => h.SahipKullaniciId == kullaniciId);
        }

        var hayvanlar = await hayvanSorgu.OrderBy(h => h.Ad).ToListAsync();
        var hizmetler = await _hizmetServisi.Sorgula().Where(h => h.AktifMi).OrderBy(h => h.Ad).ToListAsync();
        var hekimler = await _veterinerServisi.HepsiniGetirAsync();

        ViewBag.HayvanListesi = new SelectList(
            hayvanlar.Select(h => new { h.Id, Metin = $"{h.Ad} ({h.Tur})" }),
            "Id", "Metin", seciliHayvanId);

        ViewBag.HizmetListesi = new SelectList(
            hizmetler.Select(h => new { h.Id, Metin = $"{h.Ad} ({h.SureDakika} dk - {h.Ucret:N2} TL)" }),
            "Id", "Metin", seciliHizmetId);

        ViewBag.VeterinerListesi = new SelectList(
            hekimler.Select(v => new { v.Id, Metin = $"{v.AdSoyad} ({v.CalismaSaatleri})" }),
            "Id", "Metin", seciliVeterinerId);

        ViewBag.SaatListesi = new SelectList(SaatSecenekleri, seciliSaat);
        ViewBag.HekimDetaylari = hekimler;
    }
}