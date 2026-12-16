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
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
    }

    public async Task<Veteriner?> IdIleGetirAsync(int id)
    {
        return await _db.Veterinerler
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .FirstOrDefaultAsync(v => v.Id == id);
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
        if (hekim == null) return false;

        hekim.AdSoyad = girdi.AdSoyad!.Trim();
        hekim.Uzmanlik = girdi.Uzmanlik!.Trim();
        hekim.Eposta = girdi.Eposta!.Trim();
        hekim.CalismaSaatleri = girdi.CalismaSaatleri!.Trim();
        hekim.DeneyimYili = girdi.DeneyimYili!.Value;
        hekim.BugunMusaitMi = girdi.BugunMusaitMi;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task HizmetleriGuncelleAsync(int veterinerId, List<int>? hizmetIdleri)
    {
        var secilenler = (hizmetIdleri ?? new List<int>()).Distinct().ToList();

        var mevcutlar = await _db.VeterinerHizmetler
            .Where(vh => vh.VeterinerId == veterinerId)
            .ToListAsync();

        var silinecekler = mevcutlar.Where(vh => !secilenler.Contains(vh.HizmetId)).ToList();
        if (silinecekler.Count > 0)
            _db.VeterinerHizmetler.RemoveRange(silinecekler);

        var mevcutIdler = mevcutlar.Select(vh => vh.HizmetId).ToHashSet();
        foreach (var hizmetId in secilenler.Where(id => !mevcutIdler.Contains(id)))
        {
            _db.VeterinerHizmetler.Add(new VeterinerHizmet
            {
                VeterinerId = veterinerId,
                HizmetId = hizmetId
            });
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> SilAsync(int id)
    {
        var hekim = await _db.Veterinerler.FindAsync(id);
        if (hekim == null) return false;

        _db.Veterinerler.Remove(hekim);
        await _db.SaveChangesAsync();
        return true;
    }
}