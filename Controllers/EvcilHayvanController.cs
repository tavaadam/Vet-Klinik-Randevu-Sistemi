using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class EvcilHayvanController : Controller
{
    private static readonly string[] Turler = { "Kedi", "Köpek", "Kuş", "Kemirgen", "Diğer" };

    private readonly IEvcilHayvanServisi _evcilHayvanServisi;

    public EvcilHayvanController(IEvcilHayvanServisi evcilHayvanServisi)
    {
        _evcilHayvanServisi = evcilHayvanServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] string? tur, [FromQuery] string? kelime, [FromQuery] string? sirala)
    {
        IQueryable<EvcilHayvan> sorgu = _evcilHayvanServisi.Sorgula();

        if (!string.IsNullOrWhiteSpace(tur))
        {
            sorgu = sorgu.Where(h => h.Tur == tur);
        }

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

        var onayBekleyenSayisi = await sorgu.CountAsync(h => !h.KlinikOnayliMi);
        var liste = await sorgu.ToListAsync();

        ViewBag.TurListesi = new SelectList(Turler, tur);
        ViewData["ArananKelime"] = kelime;
        ViewData["SeciliSirala"] = sirala;
        ViewBag.OnayBekleyenSayisi = onayBekleyenSayisi;

        return View(liste);
    }

    [HttpGet]
    public async Task<IActionResult> Detay([FromRoute] int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null)
        {
            return NotFound();
        }

        ViewData["IstekMetodu"] = Request.Method;
        ViewData["AktifRol"] = HttpContext.Session.GetString("AktifRol") ?? "Uye";
        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var aktifRol = HttpContext.Session.GetString("AktifRol") ?? "Uye";
        if (aktifRol != "Veteriner")
        {
            TempData["UyariMesaji"] = "Hasta kaydını onaylamak için oturum rolünüzün 'Veteriner' olması gerekir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (!await _evcilHayvanServisi.KlinikOnaylaAsync(id))
        {
            return NotFound();
        }

        TempData["BasariMesaji"] = "Evcil hayvan kaydı klinik tarafından onaylandı.";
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
        if (!string.IsNullOrWhiteSpace(girdi.Ad) && !string.IsNullOrWhiteSpace(girdi.SahipAdSoyad))
        {
            var mevcutKayitlar = await _evcilHayvanServisi.Sorgula()
                .Select(h => new { h.Ad, h.SahipAdSoyad })
                .ToListAsync();

            var mukerrerKayit = mevcutKayitlar.Any(h =>
                string.Equals(h.Ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                string.Equals(h.SahipAdSoyad, girdi.SahipAdSoyad.Trim(), StringComparison.CurrentCultureIgnoreCase));

            if (mukerrerKayit)
            {
                ModelState.AddModelError(string.Empty, "Bu hayvan sahibine ait aynı isimde bir evcil hayvan kaydı zaten mevcuttur.");
            }
        }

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
            KlinikOnayliMi = false
        };

        await _evcilHayvanServisi.EkleAsync(yeniHayvan);

        TempData["BasariMesaji"] = $"'{yeniHayvan.Ad}' isimli evcil hayvan kaydı veritabanına eklendi.";
        TempData["SonEklenenHayvan"] = yeniHayvan.Ad;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null)
        {
            return NotFound();
        }

        var vm = new EvcilHayvanEkleViewModel
        {
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            SahipAdSoyad = hayvan.SahipAdSoyad,
            SahipTelefon = hayvan.SahipTelefon
        };

        ViewData["EvcilHayvanId"] = hayvan.Id;
        ViewBag.TurListesi = new SelectList(Turler, hayvan.Tur);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, EvcilHayvanEkleViewModel girdi)
    {
        if (await _evcilHayvanServisi.IdIleGetirAsync(id) == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(girdi.Ad) && !string.IsNullOrWhiteSpace(girdi.SahipAdSoyad))
        {
            var digerKayitlar = await _evcilHayvanServisi.Sorgula()
                .Where(h => h.Id != id)
                .Select(h => new { h.Ad, h.SahipAdSoyad })
                .ToListAsync();

            var mukerrerKayit = digerKayitlar.Any(h =>
                string.Equals(h.Ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase) &&
                string.Equals(h.SahipAdSoyad, girdi.SahipAdSoyad.Trim(), StringComparison.CurrentCultureIgnoreCase));

            if (mukerrerKayit)
            {
                ModelState.AddModelError(string.Empty, "Bu hayvan sahibine ait aynı isimde başka bir evcil hayvan kaydı zaten mevcuttur.");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewData["EvcilHayvanId"] = id;
            ViewBag.TurListesi = new SelectList(Turler, girdi.Tur);
            return View(girdi);
        }

        await _evcilHayvanServisi.GuncelleAsync(id, girdi);

        TempData["BasariMesaji"] = $"'{girdi.Ad!.Trim()}' hasta kartı güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id.Value);
        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id);
        if (hayvan == null)
        {
            return NotFound();
        }

        var silinenAd = hayvan.Ad;
        await _evcilHayvanServisi.SilAsync(id);

        TempData["BasariMesaji"] = $"'{silinenAd}' ve ilişkili aşı kayıtları veritabanından silindi.";
        return RedirectToAction(nameof(Index));
    }
}
