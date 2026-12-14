using Microsoft.EntityFrameworkCore;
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

    public IQueryable<EvcilHayvan> Sorgula()
    {
        return _db.EvcilHayvanlar;
    }

    public async Task<List<EvcilHayvan>> HepsiniGetirAsync()
    {
        return await _db.EvcilHayvanlar
            .OrderBy(e => e.Ad)
            .ToListAsync();
    }

    public async Task<EvcilHayvan?> IdIleGetirAsync(int id)
    {
        return await _db.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<int> ToplamSayiGetirAsync()
    {
        return await _db.EvcilHayvanlar.CountAsync();
    }

    public async Task EkleAsync(EvcilHayvan yeniHayvan)
    {
        _db.EvcilHayvanlar.Add(yeniHayvan);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> GuncelleAsync(int id, EvcilHayvanEkleViewModel girdi)
    {
        var hayvan = await _db.EvcilHayvanlar.FindAsync(id);
        if (hayvan == null)
        {
            return false;
        }

        hayvan.Ad = girdi.Ad!.Trim();
        hayvan.Tur = girdi.Tur!.Trim();
        hayvan.Irk = string.IsNullOrWhiteSpace(girdi.Irk) ? "Belirtilmedi" : girdi.Irk.Trim();
        hayvan.DogumTarihi = girdi.DogumTarihi!.Value;
        hayvan.Kilo = girdi.Kilo!.Value;
        hayvan.SahipAdSoyad = girdi.SahipAdSoyad!.Trim();
        hayvan.SahipTelefon = string.IsNullOrWhiteSpace(girdi.SahipTelefon) ? null : girdi.SahipTelefon.Trim();

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var hayvan = await _db.EvcilHayvanlar.FindAsync(id);
        if (hayvan == null)
        {
            return false;
        }

        // AsiKayitlari uzerinde ON DELETE CASCADE tanimli oldugu icin bagli asilari veritabani otomatik siler
        _db.EvcilHayvanlar.Remove(hayvan);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> KlinikOnaylaAsync(int id)
    {
        var hayvan = await _db.EvcilHayvanlar.FindAsync(id);
        if (hayvan == null)
        {
            return false;
        }

        hayvan.KlinikOnayliMi = true;
        await _db.SaveChangesAsync();
        return true;
    }
}
