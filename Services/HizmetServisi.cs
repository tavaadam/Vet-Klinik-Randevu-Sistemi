using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class HizmetServisi : IHizmetServisi
{
    private static readonly List<Hizmet> _hizmetler = new()
    {
        new Hizmet { Id = 1, Ad = "Genel Muayene", SureDakika = 30, Ucret = 750 },
        new Hizmet { Id = 2, Ad = "Karma Asi Uygulamasi", SureDakika = 20, Ucret = 900 },
        new Hizmet { Id = 3, Ad = "Kisirlastirma Operasyonu", SureDakika = 90, Ucret = 4500 },
        new Hizmet { Id = 4, Ad = "Dis Taslari Temizligi", SureDakika = 45, Ucret = 2000 }
    };

    public List<Hizmet> HepsiniGetir()
    {
        return _hizmetler;
    }

    public Hizmet? IdIleGetir(int id)
    {
        return _hizmetler.FirstOrDefault(h => h.Id == id);
    }
}
