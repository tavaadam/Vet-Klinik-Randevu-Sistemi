using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public class HizmetServisi : IHizmetServisi
{
    private readonly VetKlinikContext _db;

    public HizmetServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public IQueryable<Hizmet> Sorgula()
    {
        return _db.Hizmetler.Include(h => h.Kategori);
    }

    public async Task<List<Hizmet>> HepsiniGetirAsync()
    {
        return await _db.Hizmetler
            .Include(h => h.Kategori)
            .OrderBy(h => h.Ad)
            .ToListAsync();
    }

    public async Task<List<Hizmet>> OneCikanlariGetirAsync(int adet)
    {
        return await _db.Hizmetler
            .Include(h => h.Kategori)
            .OrderBy(h => h.Id)
            .Take(adet)
            .ToListAsync();
    }

    public async Task<List<Kategori>> KategorileriGetirAsync()
    {
        return await _db.Kategoriler
            .OrderBy(k => k.Ad)
            .ToListAsync();
    }

    public async Task<List<KategoriSatiriViewModel>> KategoriOzetiGetirAsync()
    {
        return await _db.Kategoriler
            .OrderBy(k => k.Ad)
            .Select(k => new KategoriSatiriViewModel
            {
                Id = k.Id,
                Ad = k.Ad,
                HizmetSayisi = k.Hizmetler.Count
            })
            .ToListAsync();
    }

    public async Task<Hizmet?> IdIleGetirAsync(int id)
    {
        return await _db.Hizmetler
            .Include(h => h.Kategori)
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    public async Task<int> ToplamSayiGetirAsync()
    {
        return await _db.Hizmetler.CountAsync();
    }

    public async Task<KlinikIstatistikViewModel> IstatistikGetirAsync()
    {
        var toplamHizmet = await _db.Hizmetler.CountAsync();
        var yaklasanSinir = DateTime.Today.AddDays(30);

        var vm = new KlinikIstatistikViewModel
        {
            ToplamHizmetSayisi = toplamHizmet,
            EkonomikHizmetSayisi = await _db.Hizmetler.CountAsync(h => h.Ucret <= 1000m),
            ToplamListeUcreti = toplamHizmet > 0 ? await _db.Hizmetler.SumAsync(h => h.Ucret) : 0m,
            OrtalamaHizmetUcreti = toplamHizmet > 0 ? await _db.Hizmetler.AverageAsync(h => h.Ucret) : 0m,
            EnDusukUcret = toplamHizmet > 0 ? await _db.Hizmetler.MinAsync(h => h.Ucret) : 0m,
            EnYuksekUcret = toplamHizmet > 0 ? await _db.Hizmetler.MaxAsync(h => h.Ucret) : 0m,
            YuksekUcretliIslemVarMi = await _db.Hizmetler.AnyAsync(h => h.Ucret >= 3000m),
            TumHizmetlerAktifMi = await _db.Hizmetler.AllAsync(h => h.AktifMi),
            YaklasanAsiSayisi = await _db.AsiKayitlari.CountAsync(a => a.SonrakiDozTarihi <= yaklasanSinir),

            KategoriOzetleri = await _db.Hizmetler
                .GroupBy(h => new { h.KategoriId, KategoriAdi = h.Kategori!.Ad })
                .Select(g => new KategoriOzetViewModel
                {
                    KategoriId = g.Key.KategoriId,
                    KategoriAdi = g.Key.KategoriAdi,
                    HizmetAdedi = g.Count(),
                    OrtalamaUcret = g.Average(h => h.Ucret),
                    OrtalamaSureDakika = g.Average(h => h.SureDakika)
                })
                .OrderByDescending(o => o.HizmetAdedi)
                .ToListAsync(),

            HayvanTurOzetleri = await (from h in _db.EvcilHayvanlar
                                       group h by h.Tur into g
                                       orderby g.Count() descending
                                       select new TurOzetViewModel
                                       {
                                           TurAdi = g.Key,
                                           HastaSayisi = g.Count(),
                                           OrtalamaKilo = g.Average(x => x.Kilo)
                                       }).ToListAsync(),

            UzmanlikAlanlari = await _db.Veterinerler
                .Select(v => v.Uzmanlik)
                .Distinct()
                .OrderBy(u => u)
                .ToListAsync(),

            KayitliHayvanSahipleri = await _db.EvcilHayvanlar
                .Select(h => h.SahipAdSoyad)
                .Distinct()
                .OrderBy(s => s)
                .ToListAsync()
        };

        return vm;
    }

    public async Task<SorguKarsilastirmaViewModel> SorguKarsilastirAsync(bool duzelt)
    {
        var satirlar = new List<HizmetKategoriSatiriViewModel>();

        if (duzelt)
        {
            // Include ile tek INNER JOIN sorgusunda hem hizmetler hem kategorileri gelir
            var hizmetler = await _db.Hizmetler
                .Include(h => h.Kategori)
                .OrderBy(h => h.Id)
                .ToListAsync();

            foreach (var h in hizmetler)
            {
                satirlar.Add(new HizmetKategoriSatiriViewModel
                {
                    HizmetId = h.Id,
                    HizmetAdi = h.Ad,
                    KategoriAdi = h.Kategori?.Ad ?? "-",
                    Ucret = h.Ucret
                });
            }

            return new SorguKarsilastirmaViewModel
            {
                DuzeltildiMi = true,
                ToplamSqlSorguSayisi = 1,
                Satirlar = satirlar
            };
        }

        // N+1 ornegi: 1 sorgu hizmetler icin, her hizmet icin dongude 1'er kategori sorgusu (1 + N)
        var liste = await _db.Hizmetler.OrderBy(h => h.Id).ToListAsync();
        foreach (var h in liste)
        {
            var kategoriAdi = await _db.Kategoriler
                .Where(k => k.Id == h.KategoriId)
                .Select(k => k.Ad)
                .FirstAsync();

            satirlar.Add(new HizmetKategoriSatiriViewModel
            {
                HizmetId = h.Id,
                HizmetAdi = h.Ad,
                KategoriAdi = kategoriAdi,
                Ucret = h.Ucret
            });
        }

        return new SorguKarsilastirmaViewModel
        {
            DuzeltildiMi = false,
            ToplamSqlSorguSayisi = 1 + liste.Count,
            Satirlar = satirlar
        };
    }

    public async Task EkleAsync(Hizmet yeniHizmet)
    {
        _db.Hizmetler.Add(yeniHizmet);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> GuncelleAsync(int id, HizmetEkleViewModel girdi)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return false;
        }

        hizmet.Ad = girdi.Ad!.Trim();
        hizmet.KategoriId = girdi.KategoriId!.Value;
        hizmet.Aciklama = string.IsNullOrWhiteSpace(girdi.Aciklama)
            ? "Klinik standart hizmet uygulaması."
            : girdi.Aciklama.Trim();
        hizmet.SureDakika = girdi.SureDakika!.Value;
        hizmet.Ucret = girdi.Ucret!.Value;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var hizmet = await _db.Hizmetler.FindAsync(id);
        if (hizmet == null)
        {
            return false;
        }

        _db.Hizmetler.Remove(hizmet);
        await _db.SaveChangesAsync();
        return true;
    }
}
