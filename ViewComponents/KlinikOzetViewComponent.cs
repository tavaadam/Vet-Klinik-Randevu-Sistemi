using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.ViewComponents;

public class KlinikOzetViewComponent : ViewComponent
{
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;
    private readonly IAsiKaydiServisi _asiKaydiServisi;

    public KlinikOzetViewComponent(
        IHizmetServisi hizmetServisi,
        IVeterinerServisi veterinerServisi,
        IEvcilHayvanServisi evcilHayvanServisi,
        IAsiKaydiServisi asiKaydiServisi)
    {
        _hizmetServisi = hizmetServisi;
        _veterinerServisi = veterinerServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
        _asiKaydiServisi = asiKaydiServisi;
    }

    public IViewComponentResult Invoke()
    {
        var ozet = new KlinikOzetModel
        {
            ToplamHizmetSayisi = _hizmetServisi.HepsiniGetir().Count,
            ToplamVeterinerSayisi = _veterinerServisi.HepsiniGetir().Count,
            ToplamEvcilHayvanSayisi = _evcilHayvanServisi.HepsiniGetir().Count,
            ToplamAsiKaydiSayisi = _asiKaydiServisi.HepsiniGetir().Count
        };

        return View(ozet);
    }
}
