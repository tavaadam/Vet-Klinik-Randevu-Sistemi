using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class SepetController : Controller
{
    private const string SepetAnahtari = "HizmetSepeti";
    private const string SayacAnahtari = "SepetGoruntulemeSayisi";

    private readonly IHizmetServisi _hizmetServisi;

    public SepetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Session uzerinde int sayac okuma ve yazma
        var sayac = (HttpContext.Session.GetInt32(SayacAnahtari) ?? 0) + 1;
        HttpContext.Session.SetInt32(SayacAnahtari, sayac);
        ViewData["SepetGoruntulemeSayisi"] = sayac;

        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>(SepetAnahtari) ?? new List<SepetSatiri>();
        return View(sepet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Ekle(int id)
    {
        // Ucret ve sure istemciden alinmaz; sunucudaki servisten okunur
        var hizmet = _hizmetServisi.IdIleGetir(id);
        if (hizmet == null)
        {
            return NotFound();
        }

        // 1. Oku -> 2. Degistir -> 3. Geri Yaz (NesneYaz unutulursa sepet bos kalir)
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>(SepetAnahtari) ?? new List<SepetSatiri>();
        var mevcutSatir = sepet.FirstOrDefault(s => s.HizmetId == hizmet.Id);

        if (mevcutSatir == null)
        {
            sepet.Add(new SepetSatiri
            {
                HizmetId = hizmet.Id,
                HizmetAdi = hizmet.Ad,
                SureDakika = hizmet.SureDakika,
                BirimUcret = hizmet.Ucret,
                Adet = 1
            });
        }
        else
        {
            mevcutSatir.Adet++;
        }

        HttpContext.Session.NesneYaz(SepetAnahtari, sepet);

        TempData["BasariMesaji"] = $"'{hizmet.Ad}' hizmet planlama sepetinize eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Azalt(int id)
    {
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>(SepetAnahtari) ?? new List<SepetSatiri>();
        var satir = sepet.FirstOrDefault(s => s.HizmetId == id);

        if (satir != null)
        {
            if (satir.Adet > 1)
            {
                satir.Adet--;
            }
            else
            {
                sepet.Remove(satir);
            }

            HttpContext.Session.NesneYaz(SepetAnahtari, sepet);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sil(int id)
    {
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>(SepetAnahtari) ?? new List<SepetSatiri>();
        var silinen = sepet.RemoveAll(s => s.HizmetId == id);

        if (silinen > 0)
        {
            HttpContext.Session.NesneYaz(SepetAnahtari, sepet);
            TempData["BasariMesaji"] = "Seçilen hizmet planlama sepetinden çıkarıldı.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Temizle()
    {
        HttpContext.Session.Remove(SepetAnahtari);
        TempData["BasariMesaji"] = "Hizmet planlama sepetiniz temizlendi.";
        return RedirectToAction(nameof(Index));
    }
}
