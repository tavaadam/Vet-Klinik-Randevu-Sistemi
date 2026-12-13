using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private const string SonHizmetCerezAdi = "SonIncelenenHizmet";
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;
    private readonly IAsiKaydiServisi _asiKaydiServisi;

    public HizmetController(
        IHizmetServisi hizmetServisi,
        IVeterinerServisi veterinerServisi,
        IEvcilHayvanServisi evcilHayvanServisi,
        IAsiKaydiServisi asiKaydiServisi)
    {
        _hizmetServisi = hizmetServisi;
        _veterinerServisi = veterinerServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
        _asiKaydiServisi = asiKaydiServisi;
    }

    [HttpGet]
    public IActionResult Index(
        [FromQuery] string? kategori,
        [FromQuery] string? kelime,
        [FromQuery] string? sirala,
        [FromQuery] int sayfa = 1)
    {
        if (int.TryParse(Request.Cookies[SonHizmetCerezAdi], out var sonHizmetId))
        {
            ViewData["SonIncelenenHizmet"] = _hizmetServisi.IdIleGetir(sonHizmetId);
        }

        ViewBag.KategoriListesi = new SelectList(_hizmetServisi.KategorileriGetir(), kategori);

        // Veritabanindan liste cekildikten sonra LINQ suzme, siralama ve sayfalama adimlari uygulanir
        IEnumerable<Hizmet> sorgu = _hizmetServisi.HepsiniGetir();

        if (!string.IsNullOrWhiteSpace(kategori))
        {
            sorgu = sorgu.Where(h => string.Equals(h.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(kelime))
        {
            var aranan = kelime.Trim();
            sorgu = sorgu.Where(h =>
                h.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                h.Aciklama.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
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
        var toplamKayit = sorgu.Count();
        var toplamSayfa = Math.Max(1, (int)Math.Ceiling(toplamKayit / (double)sayfaBoyu));
        var gecerliSayfa = Math.Clamp(sayfa, 1, toplamSayfa);

        var vm = new HizmetListeViewModel
        {
            SeciliKategori = kategori,
            ArananKelime = kelime,
            Sirala = seciliSiralama,
            Sayfa = gecerliSayfa,
            SayfaBoyu = sayfaBoyu,
            ToplamHizmet = toplamKayit,
            ToplamSayfa = toplamSayfa,
            Hizmetler = sorgu
                .Skip((gecerliSayfa - 1) * sayfaBoyu)
                .Take(sayfaBoyu)
                .ToList()
        };

        return View(vm);
    }

    [HttpGet]
    public IActionResult Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = _hizmetServisi.IdIleGetir(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        // [NotMapped] ozelligi doldurulur (veritabanina yazilmaz)
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti") ?? new List<SepetSatiri>();
        hizmet.PlanlamadaSeciliMi = sepet.Any(s => s.HizmetId == hizmet.Id);

        Response.Cookies.Append(SonHizmetCerezAdi, hizmet.Id.ToString(), new CookieOptions
        {
            Expires = DateTimeOffset.Now.AddDays(30),
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax
        });

        ViewData["BenzerHizmetler"] = _hizmetServisi.HepsiniGetir()
            .Where(h => h.Kategori == hizmet.Kategori && h.Id != hizmet.Id)
            .OrderBy(h => h.Ucret)
            .ThenBy(h => h.Ad)
            .Take(3)
            .ToList();

        return View(hizmet);
    }

    [HttpGet]
    public IActionResult Istatistik()
    {
        var hizmetler = _hizmetServisi.HepsiniGetir();
        var hekimler = _veterinerServisi.HepsiniGetir();
        var hayvanlar = _evcilHayvanServisi.HepsiniGetir();
        var asilar = _asiKaydiServisi.HepsiniGetir();

        var vm = new KlinikIstatistikViewModel
        {
            ToplamHizmetSayisi = hizmetler.Count(),
            EkonomikHizmetSayisi = hizmetler.Count(h => h.Ucret <= 1000),
            ToplamListeUcreti = hizmetler.Sum(h => h.Ucret),
            OrtalamaHizmetUcreti = hizmetler.Any() ? hizmetler.Average(h => h.Ucret) : 0,
            EnDusukUcret = hizmetler.Any() ? hizmetler.Min(h => h.Ucret) : 0,
            EnYuksekUcret = hizmetler.Any() ? hizmetler.Max(h => h.Ucret) : 0,
            YuksekUcretliIslemVarMi = hizmetler.Any(h => h.Ucret >= 3000),
            TumHizmetlerAktifMi = hizmetler.All(h => h.AktifMi),
            YaklasanAsiSayisi = asilar.Count(a => a.SonrakiDozTarihi <= DateTime.Today.AddDays(30)),

            KategoriOzetleri = hizmetler
                .GroupBy(h => h.Kategori)
                .Select(g => new KategoriOzetViewModel
                {
                    KategoriAdi = g.Key,
                    HizmetAdedi = g.Count(),
                    OrtalamaUcret = g.Average(h => h.Ucret),
                    OrtalamaSureDakika = g.Average(h => h.SureDakika)
                })
                .OrderByDescending(o => o.HizmetAdedi)
                .ThenBy(o => o.KategoriAdi)
                .ToList(),

            HayvanTurOzetleri = (from h in hayvanlar
                                 group h by h.Tur into g
                                 orderby g.Count() descending
                                 select new TurOzetViewModel
                                 {
                                     TurAdi = g.Key,
                                     HastaSayisi = g.Count(),
                                     OrtalamaKilo = g.Average(x => x.Kilo)
                                 }).ToList(),

            UzmanlikAlanlari = hekimler
                .Select(v => v.Uzmanlik)
                .Distinct()
                .OrderBy(u => u)
                .ToList(),

            KayitliHayvanSahipleri = hayvanlar
                .Select(h => h.SahipAdSoyad)
                .Distinct()
                .OrderBy(s => s)
                .ToList()
        };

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
    public IActionResult Ara([FromQuery] string? kelime)
    {
        ViewData["ArananKelime"] = kelime;

        if (string.IsNullOrWhiteSpace(kelime))
        {
            return View(_hizmetServisi.HepsiniGetir());
        }

        var sonuclar = _hizmetServisi.HepsiniGetir()
            .Where(h => h.Ad.Contains(kelime.Trim(), StringComparison.CurrentCultureIgnoreCase) ||
                        h.Aciklama.Contains(kelime.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(h => h.Ad)
            .ToList();

        return View(sonuclar);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda veritabanına kaydedilir.";
        ViewBag.KategoriListesi = new SelectList(_hizmetServisi.KategorileriGetir());
        return View(new HizmetEkleViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(HizmetEkleViewModel girdi)
    {
        if (!string.IsNullOrWhiteSpace(girdi.Ad) &&
            _hizmetServisi.HepsiniGetir().Any(h => string.Equals(h.Ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
        {
            ModelState.AddModelError(nameof(HizmetEkleViewModel.Ad), "Bu isimde bir klinik hizmeti zaten kayıtlıdır.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.BilgiNotu = "Yeni tanımlanan klinik hizmetleri varsayılan olarak aktif durumda veritabanına kaydedilir.";
            ViewBag.KategoriListesi = new SelectList(_hizmetServisi.KategorileriGetir(), girdi.Kategori);
            return View(girdi);
        }

        var yeniHizmet = new Hizmet
        {
            Ad = girdi.Ad!.Trim(),
            Kategori = girdi.Kategori!.Trim(),
            Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
                ? "Klinik standart hizmet uygulaması."
                : girdi.Aciklama.Trim(),
            SureDakika = girdi.SureDakika!.Value,
            Ucret = girdi.Ucret!.Value,
            AktifMi = true
        };

        _hizmetServisi.Ekle(yeniHizmet);

        TempData["BasariMesaji"] = $"'{yeniHizmet.Ad}' hizmeti veritabanına eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Duzenle(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = _hizmetServisi.IdIleGetir(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        var vm = new HizmetEkleViewModel
        {
            Ad = hizmet.Ad,
            Kategori = hizmet.Kategori,
            Aciklama = hizmet.Aciklama,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret
        };

        ViewData["HizmetId"] = hizmet.Id;
        ViewBag.KategoriListesi = new SelectList(_hizmetServisi.KategorileriGetir(), hizmet.Kategori);
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Duzenle(int id, HizmetEkleViewModel girdi)
    {
        if (_hizmetServisi.IdIleGetir(id) == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(girdi.Ad) &&
            _hizmetServisi.HepsiniGetir().Any(h =>
                h.Id != id &&
                string.Equals(h.Ad, girdi.Ad.Trim(), StringComparison.CurrentCultureIgnoreCase)))
        {
            ModelState.AddModelError(nameof(HizmetEkleViewModel.Ad), "Bu isimde başka bir klinik hizmeti zaten kayıtlıdır.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["HizmetId"] = id;
            ViewBag.KategoriListesi = new SelectList(_hizmetServisi.KategorileriGetir(), girdi.Kategori);
            return View(girdi);
        }

        _hizmetServisi.Guncelle(id, girdi);

        TempData["BasariMesaji"] = $"'{girdi.Ad!.Trim()}' hizmeti güncellendi.";
        return RedirectToAction(nameof(Detay), new { id });
    }

    [HttpGet]
    public IActionResult Sil(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hizmet = _hizmetServisi.IdIleGetir(id.Value);
        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public IActionResult SilOnay(int id)
    {
        var hizmet = _hizmetServisi.IdIleGetir(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        var silinenAd = hizmet.Ad;
        _hizmetServisi.Sil(id);

        // Sepette silinen hizmet varsa oturum sepetinden de cikar
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti");
        if (sepet != null && sepet.RemoveAll(s => s.HizmetId == id) > 0)
        {
            HttpContext.Session.NesneYaz("HizmetSepeti", sepet);
        }

        TempData["BasariMesaji"] = $"'{silinenAd}' hizmeti veritabanından silindi.";
        return RedirectToAction(nameof(Index));
    }
}
