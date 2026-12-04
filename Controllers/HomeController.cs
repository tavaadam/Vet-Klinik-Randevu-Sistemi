using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHizmetServisi _hizmetServisi;

    public HomeController(ILogger<HomeController> logger, IHizmetServisi hizmetServisi)
    {
        _logger = logger;
        _hizmetServisi = hizmetServisi;
    }

    public IActionResult Index()
    {
        var oneCikanHizmetler = _hizmetServisi.HepsiniGetir().Take(3).ToList();
        return View(oneCikanHizmetler);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
