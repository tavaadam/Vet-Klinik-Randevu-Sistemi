using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public class AsiKaydiServisi : IAsiKaydiServisi
{
    private readonly VetKlinikContext _db;

    public AsiKaydiServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public List<AsiKaydi> HepsiniGetir()
    {
        return _db.AsiKayitlari
            .ToList()
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToList();
    }

    public List<AsiKaydi> HayvanaGoreGetir(int evcilHayvanId)
    {
        return _db.AsiKayitlari
            .ToList()
            .Where(a => a.EvcilHayvanId == evcilHayvanId)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToList();
    }

    public AsiKaydi? IdIleGetir(int id)
    {
        return _db.AsiKayitlari.Find(id);
    }

    public void Ekle(AsiKaydi yeniAsi)
    {
        _db.AsiKayitlari.Add(yeniAsi);
        _db.SaveChanges();
    }

    public bool Guncelle(int id, AsiKaydiEkleViewModel girdi, EvcilHayvan hayvan)
    {
        var kayit = _db.AsiKayitlari.Find(id);
        if (kayit == null)
        {
            return false;
        }

        kayit.EvcilHayvanId = hayvan.Id;
        kayit.EvcilHayvanAdi = hayvan.Ad;
        kayit.AsiAdi = girdi.AsiAdi!.Trim();
        kayit.YapildigiTarih = girdi.YapildigiTarih!.Value;
        kayit.SonrakiDozTarihi = girdi.SonrakiDozTarihi!.Value;
        kayit.Notlar = string.IsNullOrWhiteSpace(girdi.Notlar) ? null : girdi.Notlar.Trim();

        _db.SaveChanges();
        return true;
    }

    public bool Sil(int id)
    {
        var kayit = _db.AsiKayitlari.Find(id);
        if (kayit == null)
        {
            return false;
        }

        _db.AsiKayitlari.Remove(kayit);
        _db.SaveChanges();
        return true;
    }
}
