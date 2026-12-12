using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
    public IActionResult Index([FromQuery] string? tur, [FromQuery] string? kelime, [FromQuery] string? sirala)
    {
        IEnumerable<EvcilHayvan> sorgu = _evcilHayvanServisi.HepsiniGetir();

        if (!string.IsNullOrWhiteSpace(tur))
        {
            sorgu = sorgu.Where(h => string.Equals(h.Tur, tur, StringComparison.CurrentCultureIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(kelime))
        {
            var aranan = kelime.Trim();
            sorgu = sorgu.Where(h =>
                h.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                h.SahipAdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase));
        }

        sorgu = sirala switch
        {
            "kilo-azalan" => sorgu.OrderByDescending(h => h.Kilo).ThenBy(h => h.Ad),
            "dogum-yeni" => sorgu.OrderByDescending(h => h.DogumTarihi).ThenBy(h => h.Ad),
            _ => sorgu.OrderBy(h => h.Ad)
        };

        // Sorguyu tek seferde calistirip listeye aliyoruz (Count ve View ayni listeyi kullanir)
        var liste = sorgu.ToList();

        ViewBag.TurListesi = new SelectList(Turler, tur);
        ViewData["ArananKelime"] = kelime;
        ViewData["SeciliSirala"] = sirala;
        ViewBag.OnayBekleyenSayisi = liste.Count(h => !h.KlinikOnayliMi);

        return View(liste);
    }

    [HttpGet]
    public IActionResult Detay([FromRoute] int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound();
        }

        var hayvan = _evcilHayvanServisi.IdIleGetir(id.Value);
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
    public IActionResult Onayla(int id)
    {
        var aktifRol = HttpContext.Session.GetString("AktifRol") ?? "Uye";
        if (aktifRol != "Veteriner")
        {
            TempData["UyariMesaji"] = "Hasta kaydını onaylamak için oturum rolünüzün 'Veteriner' olması gerekir.";
            return RedirectToAction(nameof(Detay), new { id });
        }

        if (!_evcilHayvanServisi.KlinikOnayla(id))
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
    public IActionResult Ekle(EvcilHayvanEkleViewModel girdi)
    {
        if (!string.IsNullOrWhiteSpace(girdi.Ad) && !string.IsNullOrWhiteSpace(girdi.SahipAdSoyad))
        {
            var mukerrerKayit = _evcilHayvanServisi.HepsiniGetir().Any(h =>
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

        _evcilHayvanServisi.Ekle(yeniHayvan);

        TempData["BasariMesaji"] = $"'{yeniHayvan.Ad}' isimli evcil hayvan kaydı oluşturuldu (Klinik onayı bekliyor).";
        TempData["SonEklenenHayvan"] = yeniHayvan.Ad;

        return RedirectToAction(nameof(Index));
    }
}
