using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private const string SonHizmetCerezAdi = "SonIncelenenHizmet";
    private readonly IHizmetServisi _hizmetServisi;

    public HizmetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        [FromQuery] int? kategoriId,
        [FromQuery] string? kelime,
        [FromQuery] string? sirala,
        [FromQuery] int sayfa = 1)
    {
        if (int.TryParse(Request.Cookies[SonHizmetCerezAdi], out var sonHizmetId))
        {
            ViewData["SonIncelenenHizmet"] = await _hizmetServisi.IdIleGetirAsync(sonHizmetId);
        }

        var kategoriler = await _hizmetServisi.KategorileriGetirAsync();
        ViewBag.KategoriListesi = new SelectList(kategoriler, "Id", "Ad", kategoriId);

        // IQueryable<Hizmet> uzerinden suzme, siralama ve sayfalama dogrudan SQLite tarafinda calisir
        IQueryable<Hizmet> sorgu = _hizmetServisi.Sorgula();

        if (kategoriId.HasValue && kategoriId.Value > 0)
        {
            sorgu = sorgu.Where(h => h.KategoriId == kategoriId.Value);
        }

        if (!string.IsNullOrWhiteSpace(kelime))
        {
            var aranan = kelime.Trim();
            sorgu = sorgu.Where(h => h.Ad.Contains(aranan) || h.Aciklama.Contains(aranan));
        }

        var seciliSiralama = string.IsNullOrWhiteSpace(sirala) ? "ad" : sirala;
        sorgu = seciliSiralama switch
        {
            "ucret" => sorgu.OrderBy(h => h.Ucret).ThenBy(h => h.Ad),
            "ucret-azalan" => sorgu.OrderByDescending(h => h.Ucret).ThenBy(h => h.Ad),
            "sure" => sorgu.OrderBy(h => h.SureDakika).ThenBy(h => h.Ad),
            _ => sorgu.OrderBy(h => h.Ad)
        };

        const int sayfaBoyu = 4;
        var toplamKayit = await sorgu.CountAsync();
        var toplamSayfa = Math.Max(1, (int)Math.Ceiling(toplamKayit / (double)sayfaBoyu));
        var gecerliSayfa = Math.Clamp(sayfa, 1, toplamSayfa);

        var vm = new HizmetListeViewModel
        {
            SeciliKategoriId = kategoriId,
            ArananKelime = kelime,
            Sirala = seciliSiralama,
            Sayfa = gecerliSayfa,
            SayfaBoyu = sayfaBoyu,
            ToplamHizmet = toplamKayit,
            ToplamSayfa = toplamSayfa,
            Hizmetler = await sorgu
                .Skip((gecerliSayfa - 1) * sayfaBoyu)
                .Take(sayfaBoyu)
                .ToListAsync()
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = await _hizmetServisi.IdIleGetirAsync(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti") ?? new List<SepetSatiri>();
        hizmet.PlanlamadaSeciliMi = sepet.Any(s => s.HizmetId == hizmet.Id);

        Response.Cookies.Append(SonHizmetCerezAdi, hizmet.Id.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax
        });

        ViewData["BenzerHizmetler"] = await _hizmetServisi.Sorgula()
            .Where(h => h.KategoriId == hizmet.KategoriId && h.Id != hizmet.Id)
            .OrderBy(h => h.Ucret)
            .ThenBy(h => h.Ad)
            .Take(3)
            .ToListAsync();

        return View(hizmet);
    }

    [HttpGet]
    public async Task<IActionResult> Istatistik()
    {
        var vm = await _hizmetServisi.IstatistikGetirAsync();
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> SorguKarsilastir([FromQuery] bool duzelt = true)
    {
        var vm = await _hizmetServisi.SorguKarsilastirAsync(duzelt);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SonIncelenenTemizle()
    {
        Response.Cookies.Delete(SonHizmetCerezAdi);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Ara([FromQuery] string? kelime)
    {
        ViewData["ArananKelime"] = kelime;

        // StringComparison.CurrentCultureIgnoreCase SQL'e cevrilemedigi icin kayitlar bilerek bellege alinip Turkce kuralla suzulur
        var tumHizmetler = await _hizmetServisi.HepsiniGetirAsync();

        if (string.IsNullOrWhiteSpace(kelime))
        {
            return View(tumHizmetler);
        }

        var aranan = kelime.Trim();
        var sonuclar = tumHizmetler
            .Where(h => h.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        h.Aciklama.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(h => h.Ad)
            .ToList();

        return View(sonuclar);
    }

    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda veritabanına kaydedilir.";
        await KategoriSecenekleriniYukleAsync();
        return View(new HizmetEkleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(HizmetEkleViewModel girdi)
    {
        if (girdi.KategoriId.HasValue)
        {
            var kategoriler = await _hizmetServisi.KategorileriGetirAsync();
            if (!kategoriler.Any(k => k.Id == girdi.KategoriId.Value))
            {
                ModelState.AddModelError(nameof(HizmetEkleViewModel.KategoriId), "Seçilen hizmet kategorisi geçerli değil.");
            }
        }

        if (!string.IsNullOrWhiteSpace(girdi.Ad))
        {
            var mevcutAdlar = await _hizmetServisi.Sorgula().Select(h => h.Ad).ToListAsync();
            if (mevcutAdlar.Any(ad => string.Equals(ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                ModelState.AddModelError(nameof(HizmetEkleViewModel.Ad), "Bu isimde bir klinik hizmeti zaten kayıtlıdır.");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda veritabanına kaydedilir.";
            await KategoriSecenekleriniYukleAsync(girdi.KategoriId);
            return View(girdi);
        }

        var yeniHizmet = new Hizmet
        {
            Ad = girdi.Ad!.Trim(),
            KategoriId = girdi.KategoriId!.Value,
            Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
                ? "Klinik standart hizmet uygulaması."
                : girdi.Aciklama.Trim(),
            SureDakika = girdi.SureDakika!.Value,
            Ucret = girdi.Ucret!.Value,
            AktifMi = true
        };

        await _hizmetServisi.EkleAsync(yeniHizmet);

        TempData["BasariMesaji"] = $"'{yeniHizmet.Ad}' hizmeti veritabanına eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = await _hizmetServisi.IdIleGetirAsync(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        var vm = new HizmetEkleViewModel
        {
            Ad = hizmet.Ad,
            KategoriId = hizmet.KategoriId,
            Aciklama = hizmet.Aciklama,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret
        };

        ViewData["HizmetId"] = hizmet.Id;
        await KategoriSecenekleriniYukleAsync(hizmet.KategoriId);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, HizmetEkleViewModel girdi)
    {
        if (await _hizmetServisi.IdIleGetirAsync(id) == null)
        {
            return NotFound();
        }

        if (girdi.KategoriId.HasValue)
        {
            var kategoriler = await _hizmetServisi.KategorileriGetirAsync();
            if (!kategoriler.Any(k => k.Id == girdi.KategoriId.Value))
            {
                ModelState.AddModelError(nameof(HizmetEkleViewModel.KategoriId), "Seçilen hizmet kategorisi geçerli değil.");
            }
        }

        if (!string.IsNullOrWhiteSpace(girdi.Ad))
        {
            var digerAdlar = await _hizmetServisi.Sorgula()
                .Where(h => h.Id != id)
                .Select(h => h.Ad)
                .ToListAsync();

            if (digerAdlar.Any(ad => string.Equals(ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
            {
                ModelState.AddModelError(nameof(HizmetEkleViewModel.Ad), "Bu isimde başka bir klinik hizmeti zaten kayıtlıdır.");
            }
        }

        if (!ModelState.IsValid)
        {
            ViewData["HizmetId"] = id;
            await KategoriSecenekleriniYukleAsync(girdi.KategoriId);
            return View(girdi);
        }

        await _hizmetServisi.GuncelleAsync(id, girdi);

        TempData["BasariMesaji"] = $"'{girdi.Ad!.Trim()}' hizmeti güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = await _hizmetServisi.IdIleGetirAsync(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var hizmet = await _hizmetServisi.IdIleGetirAsync(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        var silinenAd = hizmet.Ad;
        await _hizmetServisi.SilAsync(id);

        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti");
        if (sepet != null && sepet.RemoveAll(s => s.HizmetId == id) > 0)
        {
            HttpContext.Session.NesneYaz("HizmetSepeti", sepet);
        }

        TempData["BasariMesaji"] = $"'{silinenAd}' hizmeti veritabanından silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task KategoriSecenekleriniYukleAsync(int? seciliId = null)
    {
        var kategoriler = await _hizmetServisi.KategorileriGetirAsync();
        ViewBag.KategoriListesi = new SelectList(kategoriler, "Id", "Ad", seciliId);
    }
}
