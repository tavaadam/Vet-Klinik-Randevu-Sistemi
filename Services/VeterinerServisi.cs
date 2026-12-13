using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public class VeterinerServisi : IVeterinerServisi
{
    private readonly VetKlinikContext _db;

    public VeterinerServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public List<Veteriner> HepsiniGetir()
    {
        return _db.Veterinerler.ToList();
    }

    public Veteriner? IdIleGetir(int id)
    {
        return _db.Veterinerler.Find(id);
    }

    public void Ekle(Veteriner yeniVeteriner)
    {
        _db.Veterinerler.Add(yeniVeteriner);
        _db.SaveChanges();
    }

    public bool Guncelle(int id, VeterinerEkleViewModel girdi)
    {
        var hekim = _db.Veterinerler.Find(id);
        if (hekim == null)
        {
            return false;
        }

        hekim.AdSoyad = girdi.AdSoyad!.Trim();
        hekim.Uzmanlik = girdi.Uzmanlik!.Trim();
        hekim.Eposta = girdi.Eposta!.Trim();
        hekim.CalismaSaatleri = girdi.CalismaSaatleri!.Trim();
        hekim.DeneyimYili = girdi.DeneyimYili!.Value;
        hekim.BugunMusaitMi = girdi.BugunMusaitMi;

        _db.SaveChanges();
        return true;
    }

    public bool Sil(int id)
    {
        var hekim = _db.Veterinerler.Find(id);
        if (hekim == null)
        {
            return false;
        }

        _db.Veterinerler.Remove(hekim);
        _db.SaveChanges();
        return true;
    }
}
