using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class EvcilHayvanController : Controller
{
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

        // Yan bilgiler ViewData ve ViewBag ile, sayfanin asil verisi @model ile tasinir
        ViewData["SeciliTur"] = tur;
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

        // HttpContext.Request kisayolu uzerinden istek metodunu yan bilgi olarak gosterelim
        ViewData["IstekMetodu"] = Request.Method;
        return View(hayvan);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new EvcilHayvanEkleViewModel());
    }

    [HttpPost]
    public IActionResult Ekle(EvcilHayvanEkleViewModel girdi)
    {
        if (!ModelState.IsValid ||
            string.IsNullOrWhiteSpace(girdi.Ad) ||
            string.IsNullOrWhiteSpace(girdi.SahipAdSoyad) ||
            girdi.Kilo <= 0)
        {
            ViewBag.HataMesaji = "Model bağlama veya veri kontrolü başarısız oldu. Lütfen tüm alanları doğru biçimde doldurunuz.";
            return View(girdi);
        }

        var yeniHayvan = new EvcilHayvan
        {
            Ad = girdi.Ad.Trim(),
            Tur = girdi.Tur.Trim(),
            Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? "Belirtilmedi" : girdi.Irk.Trim(),
            DogumTarihi = girdi.DogumTarihi,
            Kilo = girdi.Kilo,
            SahipAdSoyad = girdi.SahipAdSoyad.Trim(),
            // Over-posting onlemi: kullanici formdan KlinikOnayliMi=true gonderse bile ViewModel'de karsiligi yoktur
            KlinikOnayliMi = false
        };

        _evcilHayvanServisi.Ekle(yeniHayvan);

        // TempData basit serilestirilebilir metin tasir (nesnenin kendisi konmaz)
        TempData["BasariMesaji"] = $"'{yeniHayvan.Ad}' isimli evcil hayvan kaydı oluşturuldu (Klinik onayı bekliyor).";
        TempData["SonEklenenHayvan"] = yeniHayvan.Ad;

        // Post-Redirect-Get (PRG): F5 yapildiginda ayni kaydin tekrar eklenmesini onler
        return RedirectToAction("Index");
    }
}
