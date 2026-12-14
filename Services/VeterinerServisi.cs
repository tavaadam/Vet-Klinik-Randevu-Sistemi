using Microsoft.EntityFrameworkCore;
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

    public IQueryable<Veteriner> Sorgula()
    {
        return _db.Veterinerler;
    }

    public async Task<List<Veteriner>> HepsiniGetirAsync()
    {
        return await _db.Veterinerler
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
    }

    public async Task<Veteriner?> IdIleGetirAsync(int id)
    {
        return await _db.Veterinerler.FindAsync(id);
    }

    public async Task<int> ToplamSayiGetirAsync()
    {
        return await _db.Veterinerler.CountAsync();
    }

    public async Task EkleAsync(Veteriner yeniVeteriner)
    {
        _db.Veterinerler.Add(yeniVeteriner);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> GuncelleAsync(int id, VeterinerEkleViewModel girdi)
    {
        var hekim = await _db.Veterinerler.FindAsync(id);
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

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var hekim = await _db.Veterinerler.FindAsync(id);
        if (hekim == null)
        {
            return false;
        }

        _db.Veterinerler.Remove(hekim);
        await _db.SaveChangesAsync();
        return true;
    }
}
