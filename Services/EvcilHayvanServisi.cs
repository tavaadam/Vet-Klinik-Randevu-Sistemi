using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private readonly VetKlinikContext _db;

    public EvcilHayvanServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public List<EvcilHayvan> HepsiniGetir()
    {
        return _db.EvcilHayvanlar.ToList();
    }

    public EvcilHayvan? IdIleGetir(int id)
    {
        return _db.EvcilHayvanlar.Find(id);
    }

    public void Ekle(EvcilHayvan yeniHayvan)
    {
        _db.EvcilHayvanlar.Add(yeniHayvan);
        _db.SaveChanges();
    }

    public bool Guncelle(int id, EvcilHayvanEkleViewModel girdi)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null)
        {
            return false;
        }

        var yeniAd = girdi.Ad!.Trim();
        if (hayvan.Ad != yeniAd)
        {
            var ilgiliAsilar = _db.AsiKayitlari.ToList().Where(a => a.EvcilHayvanId == id).ToList();
            foreach (var asi in ilgiliAsilar)
            {
                asi.EvcilHayvanAdi = yeniAd;
            }
        }

        hayvan.Ad = yeniAd;
        hayvan.Tur = girdi.Tur!.Trim();
        hayvan.Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? "Belirtilmedi" : girdi.Irk.Trim();
        hayvan.DogumTarihi = girdi.DogumTarihi!.Value;
        hayvan.Kilo = girdi.Kilo!.Value;
        hayvan.SahipAdSoyad = girdi.SahipAdSoyad!.Trim();
        hayvan.SahipTelefon = string.IsNullOrWhiteSpace(girdi.SahipTelefon) ? null : girdi.SahipTelefon.Trim();

        _db.SaveChanges();
        return true;
    }

    public bool Sil(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null)
        {
            return false;
        }

        var ilgiliAsilar = _db.AsiKayitlari.ToList().Where(a => a.EvcilHayvanId == id).ToList();
        foreach (var asi in ilgiliAsilar)
        {
            _db.AsiKayitlari.Remove(asi);
        }

        _db.EvcilHayvanlar.Remove(hayvan);
        _db.SaveChanges();
        return true;
    }

    public bool KlinikOnayla(int id)
    {
        var hayvan = _db.EvcilHayvanlar.Find(id);
        if (hayvan == null)
        {
            return false;
        }

        hayvan.KlinikOnayliMi = true;
        _db.SaveChanges();
        return true;
    }
}
