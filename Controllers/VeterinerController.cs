using Microsoft.AspNetCore.Mvc;

namespace VetKlinikRandevuSistemi.Controllers;

public class VeterinerController : Controller
{
    public IActionResult Index()
    {
        return Content("Veteriner Hekimler Listesi: 1- Dr. Ahmet Yilmaz (Cerrahi), 2- Dr. Zeynep Kaya (Dahiliye)");
    }

    public IActionResult Detay(int? id)
    {
        if (id == null || id <= 0)
        {
            return NotFound("Veteriner hekim bulunamadi.");
        }

        return Content($"{id} numarali veteriner hekimin detay sayfasi.");
    }

    public IActionResult Ara(string? uzmanlik)
    {
        if (string.IsNullOrWhiteSpace(uzmanlik))
        {
            return Content("Uzmanlik alanina gore arama yapmak icin ?uzmanlik=cerrahi seklinde sorgu gonderebilirsiniz.");
        }

        return Content($"Aranan uzmanlik alani: {uzmanlik}");
    }
}
