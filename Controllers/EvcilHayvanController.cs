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
    public IActionResult Index([FromQuery] string? tur, [FromQuery] string? kelime)
    {
        var liste = _evcilHayvanServisi.HepsiniGetir();

        if (!string.IsNullOrWhiteSpace(tur))
        {
            liste = liste
                .Where(h => h.Tur.Equals(tur, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(kelime))
        {
            liste = liste
                .Where(h => h.Ad.Contains(kelime, StringComparison.OrdinalIgnoreCase) ||
                            h.SahipAdSoyad.Contains(kelime, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        ViewBag.TurListesi = new SelectList(Turler, tur);
        ViewData["ArananKelime"] = kelime;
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
        // Yetki bilgisi Cookie'den degil, yalnizca sunucu tarafindaki Session'dan okunur
        ViewData["AktifRol"] = HttpContext.Session.GetString("AktifRol") ?? "Uye";
        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Onayla(int id)
    {
        // Hafta 7 Guvenlik Kurali: Rol kontrolu istemci verisinden (Cookie) degil Session'dan yapilir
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
