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
public class EvcilHayvanController : Controller
{
    private static readonly string[] Turler = { "Kedi", "Köpek", "Kuş", "Kemirgen", "Diğer" };
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;

    public EvcilHayvanController(IEvcilHayvanServisi evcilHayvanServisi)
    {
        _evcilHayvanServisi = evcilHayvanServisi;
    }

    private bool PersonelMi() => User.IsInRole("Admin") || User.IsInRole("Veteriner");
    private string? AktifKullaniciId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private bool ErisimYetkisiVarMi(EvcilHayvan hayvan) =>
        PersonelMi() || hayvan.SahipKullaniciId == AktifKullaniciId();

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] string? tur, [FromQuery] string? kelime, [FromQuery] string? sirala)
    {
        IQueryable<EvcilHayvan> sorgu = _evcilHayvanServisi.Sorgula();

        if (!PersonelMi())
        {
            var kullaniciId = AktifKullaniciId();
            sorgu = sorgu.Where(h => h.SahipKullaniciId == kullaniciId);
        }

        if (!string.IsNullOrWhiteSpace(tur))
            sorgu = sorgu.Where(h => h.Tur == tur);

        if (!string.IsNullOrWhiteSpace(kelime))
        {
            var aranan = kelime.Trim();
            sorgu = sorgu.Where(h => h.Ad.Contains(aranan) || h.SahipAdSoyad.Contains(aranan));
        }

        sorgu = sirala switch
        {
            "kilo-azalan" => sorgu.OrderByDescending(h => h.Kilo).ThenBy(h => h.Ad),
            "dogum-yeni" => sorgu.OrderByDescending(h => h.DogumTarihi).ThenBy(h => h.Ad),
            _ => sorgu.OrderBy(h => h.Ad)
        };

        ViewBag.OnayBekleyenSayisi = await sorgu.CountAsync(h => !h.KlinikOnayliMi);
        ViewBag.TurListesi = new SelectList(Turler, tur);
        ViewData["ArananKelime"] = kelime;
        ViewData["SeciliSirala"] = sirala;

        return View(await sorgu.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Detay([FromRoute] int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null) return NotFound();
        if (!ErisimYetkisiVarMi(hayvan)) return Forbid();

        return View(hayvan);
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        if (!await _evcilHayvanServisi.KlinikOnaylaAsync(id))
            return NotFound();

        TempData["BasariMesaji"] = "Evcil hayvan kaydı onaylandı.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        ViewBag.TurListesi = new SelectList(Turler);
        return View(new EvcilHayvanEkleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvanEkleViewModel girdi)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.TurListesi = new SelectList(Turler, girdi.Tur);
            return View(girdi);
        }

        var yeniHayvan = new EvcilHayvan
        {
            Ad = girdi.Ad!.Trim(),
            Tur = girdi.Tur!.Trim(),
            Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? "Belirtilmedi" : girdi.Irk.Trim(),
            DogumTarihi = girdi.DogumTarihi!.Value,
            Kilo = girdi.Kilo!.Value,
            SahipAdSoyad = girdi.SahipAdSoyad!.Trim(),
            SahipTelefon = string.IsNullOrWhiteSpace(girdi.SahipTelefon) ? null : girdi.SahipTelefon.Trim(),
            SahipKullaniciId = PersonelMi() ? null : AktifKullaniciId(),
            KlinikOnayliMi = PersonelMi()
        };

        await _evcilHayvanServisi.EkleAsync(yeniHayvan);
        TempData["BasariMesaji"] = $"'{yeniHayvan.Ad}' kaydı oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null) return NotFound();
        if (!ErisimYetkisiVarMi(hayvan)) return Forbid();

        ViewData["EvcilHayvanId"] = hayvan.Id;
        ViewBag.TurListesi = new SelectList(Turler, hayvan.Tur);
        return View(new EvcilHayvanEkleViewModel
        {
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            SahipAdSoyad = hayvan.SahipAdSoyad,
            SahipTelefon = hayvan.SahipTelefon
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvanEkleViewModel girdi)
    {
        var mevcut = await _evcilHayvanServisi.IdIleGetirAsync(id);
        if (mevcut == null) return NotFound();
        if (!ErisimYetkisiVarMi(mevcut)) return Forbid();

        if (!ModelState.IsValid)
        {
            ViewData["EvcilHayvanId"] = id;
            ViewBag.TurListesi = new SelectList(Turler, girdi.Tur);
            return View(girdi);
        }

        await _evcilHayvanServisi.GuncelleAsync(id, girdi);
        TempData["BasariMesaji"] = $"'{girdi.Ad!.Trim()}' bilgileri güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0) return NotFound();

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null) return NotFound();
        if (!ErisimYetkisiVarMi(hayvan)) return Forbid();

        return View(hayvan);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id);
        if (hayvan == null) return NotFound();
        if (!ErisimYetkisiVarMi(hayvan)) return Forbid();

        await _evcilHayvanServisi.SilAsync(id);
        TempData["BasariMesaji"] = $"'{hayvan.Ad}' kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }
}