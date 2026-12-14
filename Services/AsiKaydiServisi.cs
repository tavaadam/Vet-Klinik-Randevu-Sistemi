using Microsoft.EntityFrameworkCore;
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

    public IQueryable<AsiKaydi> Sorgula()
    {
        return _db.AsiKayitlari.Include(a => a.EvcilHayvan);
    }

    public async Task<List<AsiKaydi>> HepsiniGetirAsync()
    {
        return await _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToListAsync();
    }

    public async Task<List<AsiKaydi>> HayvanaGoreGetirAsync(int evcilHayvanId)
    {
        return await _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .Where(a => a.EvcilHayvanId == evcilHayvanId)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToListAsync();
    }

    public async Task<AsiKaydi?> IdIleGetirAsync(int id)
    {
        return await _db.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<int> ToplamSayiGetirAsync()
    {
        return await _db.AsiKayitlari.CountAsync();
    }

    public async Task EkleAsync(AsiKaydi yeniAsi)
    {
        _db.AsiKayitlari.Add(yeniAsi);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> GuncelleAsync(int id, AsiKaydiEkleViewModel girdi)
    {
        var kayit = await _db.AsiKayitlari.FindAsync(id);
        if (kayit == null)
        {
            return false;
        }

        kayit.EvcilHayvanId = girdi.EvcilHayvanId!.Value;
        kayit.AsiAdi = girdi.AsiAdi!.Trim();
        kayit.YapildigiTarih = girdi.YapildigiTarih!.Value;
        kayit.SonrakiDozTarihi = girdi.SonrakiDozTarihi!.Value;
        kayit.Notlar = string.IsNullOrWhiteSpace(girdi.Notlar) ? null : girdi.Notlar.Trim();

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var kayit = await _db.AsiKayitlari.FindAsync(id);
        if (kayit == null)
        {
            return false;
        }

        _db.AsiKayitlari.Remove(kayit);
        await _db.SaveChangesAsync();
        return true;
    }
}
