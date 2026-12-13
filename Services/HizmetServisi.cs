using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public class HizmetServisi : IHizmetServisi
{
    private static readonly List<string> _sabitKategoriler = new()
    {
        "Muayene ve Teşhis",
        "Aşı ve Koruma",
        "Cerrahi",
        "Bakım ve Hijyen"
    };

    private readonly VetKlinikContext _db;

    public HizmetServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public List<Hizmet> HepsiniGetir()
    {
        return _db.Hizmetler.ToList();
    }

    public List<string> KategorileriGetir()
    {
        var mevcutKategoriler = _db.Hizmetler.ToList().Select(h => h.Kategori);
        return _sabitKategoriler
            .Union(mevcutKategoriler)
            .Distinct()
            .OrderBy(k => k)
            .ToList();
    }

    public Hizmet? IdIleGetir(int id)
    {
        return _db.Hizmetler.Find(id);
    }

    public void Ekle(Hizmet yeniHizmet)
    {
        // Id veritabaninda AUTOINCREMENT ile otomatik verilir
        _db.Hizmetler.Add(yeniHizmet);
        _db.SaveChanges();
    }

    public bool Guncelle(int id, HizmetEkleViewModel girdi)
    {
        // Find ile gelen nesne context tarafindan izlenir (Change Tracking); Update() cagirmaya gerek yoktur
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
        {
            return false;
        }

        hizmet.Ad = girdi.Ad!.Trim();
        hizmet.Kategori = girdi.Kategori!.Trim();
        hizmet.Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
            ? "Klinik standart hizmet uygulaması."
            : girdi.Aciklama.Trim();
        hizmet.SureDakika = girdi.SureDakika!.Value;
        hizmet.Ucret = girdi.Ucret!.Value;

        _db.SaveChanges();
        return true;
    }

    public bool Sil(int id)
    {
        var hizmet = _db.Hizmetler.Find(id);
        if (hizmet == null)
        {
            return false;
        }

        _db.Hizmetler.Remove(hizmet);
        _db.SaveChanges();
        return true;
    }
}
