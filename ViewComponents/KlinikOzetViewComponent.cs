using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.ViewComponents;

public class KlinikOzetViewComponent : ViewComponent
{
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IVeterinerServisi _veterinerServisi;

    public KlinikOzetViewComponent(IHizmetServisi hizmetServisi, IVeterinerServisi veterinerServisi)
    {
        _hizmetServisi = hizmetServisi;
        _veterinerServisi = veterinerServisi;
    }

    public IViewComponentResult Invoke()
    {
        var ozet = new KlinikOzetModel
        {
            ToplamHizmetSayisi = _hizmetServisi.HepsiniGetir().Count,
            ToplamVeterinerSayisi = _veterinerServisi.HepsiniGetir().Count
        };

        return View(ozet);
    }
}
