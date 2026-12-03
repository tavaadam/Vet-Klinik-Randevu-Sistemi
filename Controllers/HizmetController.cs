using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HizmetController : Controller
{
    private readonly IHizmetServisi _hizmetServisi;

    public HizmetController(IHizmetServisi hizmetServisi)
    {
        _hizmetServisi = hizmetServisi;
    }

    public IActionResult Index()
    {
        var hizmetler = _hizmetServisi.HepsiniGetir();
        var metin = "Klinik Hizmetleri:\n";

        foreach (var h in hizmetler)
        {
            metin += $"{h.Id} - {h.Ad} ({h.SureDakika} dk) - {h.Ucret} TL\n";
        }

        return Content(metin);
    }

    public IActionResult Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound("Gecersiz hizmet numarasi.");
        }

        var hizmet = _hizmetServisi.IdIleGetir(id.Value);
        if (hizmet == null)
        {
            return NotFound("Aradiginiz hizmet bulunamadi.");
        }

        return Content($"Hizmet Detayi: {hizmet.Ad} | Sure: {hizmet.SureDakika} dk | Ucret: {hizmet.Ucret} TL");
    }

    public IActionResult Ara(string? kelime)
    {
        if (string.IsNullOrWhiteSpace(kelime))
        {
            return Content("Lutfen aranacak bir hizmet adi girin. Ornek: /Hizmet/Ara?kelime=asi");
        }

        var sonuclar = _hizmetServisi.HepsiniGetir()
            .Where(h => h.Ad.Contains(kelime, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (sonuclar.Count == 0)
        {
            return Content($"'{kelime}' ile eslesen hizmet bulunamadi.");
        }

        var liste = string.Join(", ", sonuclar.Select(x => x.Ad));
        return Content($"'{kelime}' aramasi sonucu bulunanlar: {liste}");
    }
}
