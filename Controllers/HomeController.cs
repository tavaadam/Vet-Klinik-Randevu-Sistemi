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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult TemaDegistir(string? secim, string? donusAdresi)
    {
        // Tema tercihi gizli bir veri olmadigi icin kalici Cookie icinde tutulabilir
        if (string.Equals(secim, "koyu", StringComparison.OrdinalIgnoreCase))
        {
            Response.Cookies.Append("Tema", "koyu", new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax
            });
        }
        else
        {
            Response.Cookies.Delete("Tema");
        }

        if (!string.IsNullOrWhiteSpace(donusAdresi) && Url.IsLocalUrl(donusAdresi))
        {
            return Redirect(donusAdresi);
        }

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
