using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.ViewComponents;

public class SepetRozetiViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var sepet = HttpContext.Session.NesneOku<List<SepetSatiri>>("HizmetSepeti") ?? new List<SepetSatiri>();
        var toplamAdet = sepet.Sum(s => s.Adet);
        return View(toplamAdet);
    }
}
