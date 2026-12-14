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

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ozet = new KlinikOzetModel
        {
            ToplamHizmetSayisi = await _hizmetServisi.ToplamSayiGetirAsync(),
            ToplamVeterinerSayisi = await _veterinerServisi.ToplamSayiGetirAsync(),
            ToplamEvcilHayvanSayisi = await _evcilHayvanServisi.ToplamSayiGetirAsync(),
            ToplamAsiKaydiSayisi = await _asiKaydiServisi.ToplamSayiGetirAsync()
        };

        return View(ozet);
    }
}
