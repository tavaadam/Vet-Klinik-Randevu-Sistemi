using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.Dtos;

namespace VetKlinikRandevuSistemi.Services;

public class RandevuServisi : IRandevuServisi
{
    private readonly VetKlinikContext _db;

    public RandevuServisi(VetKlinikContext db)
    {
        _db = db;
    }

    public IQueryable<Randevu> Sorgula()
    {
        return _db.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
            .Include(r => r.Hizmet);
    }

    public async Task<List<Randevu>> HepsiniGetirAsync()
    {
        return await Sorgula()
            .OrderByDescending(r => r.RandevuTarihi)
            .ToListAsync();
    }

    public async Task<Randevu?> IdIleGetirAsync(int id)
    {
        return await Sorgula()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<List<UygunHekimSaatModel>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih)
    {
        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null || !hizmet.AktifMi)
            return new List<UygunHekimSaatModel>();

        var hekimler = await _db.Veterinerler
            .Include(v => v.VeterinerHizmetler)
            .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        var gunBas = tarih.Date;
        var gunBit = gunBas.AddDays(1);
        var gunRandevulari = await _db.Randevular
            .Where(r => r.RandevuTarihi >= gunBas && r.RandevuTarihi < gunBit && r.Durum != RandevuDurumu.Reddedildi)
            .ToListAsync();

        var sonuc = new List<UygunHekimSaatModel>();

        foreach (var hekim in hekimler)
        {
            if (tarih.Date == DateTime.Today && !hekim.BugunMusaitMi)
                continue;

            if (!SaatAraligiCoz(hekim.CalismaSaatleri, out var mesaiBas, out var mesaiBit))
                continue;

            var bosSaatler = new List<string>();
            var islemSuresi = TimeSpan.FromMinutes(hizmet.SureDakika);

            for (var saat = mesaiBas; saat + islemSuresi <= mesaiBit; saat = saat.Add(TimeSpan.FromMinutes(30)))
            {
                var adayBas = tarih.Date.Add(saat);
                var adayBit = adayBas.AddMinutes(hizmet.SureDakika);

                if (adayBas <= DateTime.Now)
                    continue;

                var doluMu = gunRandevulari.Any(r =>
                    r.VeterinerId == hekim.Id &&
                    adayBas < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
                    adayBit > r.RandevuTarihi);

                if (!doluMu)
                    bosSaatler.Add(saat.ToString(@"hh\:mm"));
            }

            if (bosSaatler.Count > 0)
            {
                sonuc.Add(new UygunHekimSaatModel
                {
                    VeterinerId = hekim.Id,
                    VeterinerAdSoyad = hekim.AdSoyad,
                    Uzmanlik = hekim.Uzmanlik,
                    CalismaSaatleri = hekim.CalismaSaatleri,
                    BosSaatler = bosSaatler
                });
            }
        }

        return sonuc;
    }

    public async Task<List<HizmetRaporDto>> HizmetRaporuGetirAsync()
    {
        var hizmetler = await _db.Hizmetler
            .Include(h => h.Kategori)
            .Include(h => h.Randevular)
            .ToListAsync();

        return hizmetler
            .Select(h =>
            {
                var onaylilar = h.Randevular
                    .Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi)
                    .ToList();

                return new HizmetRaporDto
                {
                    HizmetId = h.Id,
                    HizmetAdi = h.Ad,
                    KategoriAdi = h.Kategori?.Ad ?? "-",
                    ToplamRandevuSayisi = h.Randevular.Count,
                    OnaylananRandevuSayisi = onaylilar.Count,
                    ToplamCiro = onaylilar.Sum(r => r.Ucret)
                };
            })
            .OrderByDescending(r => r.ToplamCiro)
            .ThenByDescending(r => r.ToplamRandevuSayisi)
            .ToList();
    }

    public async Task<(bool Basarili, string Mesaj, Randevu? Kayit)> OlusturAsync(
        int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string? sikayetNotu)
    {
        var kontrol = await MusaitlikKontrolEtAsync(evcilHayvanId, hizmetId, veterinerId, baslangic, null);
        if (!kontrol.Uygun)
            return (false, kontrol.Mesaj, null);

        var hizmet = (await _db.Hizmetler.FindAsync(hizmetId))!;

        var yeni = new Randevu
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            RandevuTarihi = baslangic,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor,
            SikayetNotu = string.IsNullOrWhiteSpace(sikayetNotu) ? null : sikayetNotu.Trim()
        };

        _db.Randevular.Add(yeni);
        await _db.SaveChangesAsync();

        var kayit = await IdIleGetirAsync(yeni.Id);
        return (true, "Randevu talebiniz 'Bekliyor' durumunda oluşturuldu.", kayit);
    }

    public async Task<(bool Basarili, string Mesaj)> GuncelleAsync(
        int id, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string? sikayetNotu)
    {
        var mevcut = await _db.Randevular.FindAsync(id);
        if (mevcut == null)
            return (false, "Randevu kaydı bulunamadı.");

        var kontrol = await MusaitlikKontrolEtAsync(evcilHayvanId, hizmetId, veterinerId, baslangic, id);
        if (!kontrol.Uygun)
            return (false, kontrol.Mesaj);

        var hizmet = (await _db.Hizmetler.FindAsync(hizmetId))!;

        mevcut.EvcilHayvanId = evcilHayvanId;
        mevcut.HizmetId = hizmetId;
        mevcut.VeterinerId = veterinerId;
        mevcut.RandevuTarihi = baslangic;
        mevcut.SureDakika = hizmet.SureDakika;
        mevcut.Ucret = hizmet.Ucret;
        mevcut.SikayetNotu = string.IsNullOrWhiteSpace(sikayetNotu) ? null : sikayetNotu.Trim();

        await _db.SaveChangesAsync();
        return (true, "Randevu bilgileri güncellendi.");
    }

    public async Task<bool> DurumGuncelleAsync(int id, string yeniDurum)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null) return false;

        randevu.Durum = yeniDurum;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MuayeneNotuKaydetAsync(int id, string muayeneNotu)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null) return false;

        randevu.MuayeneNotu = muayeneNotu.Trim();
        randevu.Durum = RandevuDurumu.Tamamlandi;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SilAsync(int id)
    {
        var randevu = await _db.Randevular.FindAsync(id);
        if (randevu == null) return false;

        _db.Randevular.Remove(randevu);
        await _db.SaveChangesAsync();
        return true;
    }

    private async Task<(bool Uygun, string Mesaj)> MusaitlikKontrolEtAsync(
        int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, int? haricRandevuId)
    {
        if (baslangic <= DateTime.Now)
            return (false, "Geçmiş bir tarih veya saate randevu alınamaz.");

        var hayvan = await _db.EvcilHayvanlar.FindAsync(evcilHayvanId);
        if (hayvan == null)
            return (false, "Seçilen evcil hayvan bulunamadı.");

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null || !hizmet.AktifMi)
            return (false, "Seçilen hizmet bulunamadı veya aktif değil.");

        var hekim = await _db.Veterinerler
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == veterinerId);
        if (hekim == null)
            return (false, "Seçilen veteriner hekim bulunamadı.");

        if (!hekim.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
            return (false, $"{hekim.AdSoyad} '{hizmet.Ad}' hizmetini vermemektedir.");

        if (baslangic.Date == DateTime.Today && !hekim.BugunMusaitMi)
            return (false, $"{hekim.AdSoyad} bugün izinli olduğu için randevu alınamaz.");

        var bitis = baslangic.AddMinutes(hizmet.SureDakika);

        if (SaatAraligiCoz(hekim.CalismaSaatleri, out var mesaiBas, out var mesaiBit))
        {
            if (baslangic.TimeOfDay < mesaiBas || bitis.TimeOfDay > mesaiBit || bitis.Date != baslangic.Date)
                return (false, $"Seçilen saat ve hizmet süresi ({hizmet.SureDakika} dk), {hekim.AdSoyad} çalışma saatleri ({hekim.CalismaSaatleri}) dışına taşmaktadır.");
        }

        var gunBas = baslangic.Date;
        var gunBit = gunBas.AddDays(1);
        var ayniGunRandevular = await _db.Randevular
            .Where(r => r.RandevuTarihi >= gunBas &&
                        r.RandevuTarihi < gunBit &&
                        r.Durum != RandevuDurumu.Reddedildi &&
                        (!haricRandevuId.HasValue || r.Id != haricRandevuId.Value))
            .ToListAsync();

        var hekimCakisma = ayniGunRandevular.FirstOrDefault(r =>
            r.VeterinerId == veterinerId &&
            baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
            bitis > r.RandevuTarihi);

        if (hekimCakisma != null)
        {
            var doluSaat = $"{hekimCakisma.RandevuTarihi:HH:mm} - {hekimCakisma.RandevuTarihi.AddMinutes(hekimCakisma.SureDakika):HH:mm}";
            return (false, $"{hekim.AdSoyad} seçilen saatte uygun değil ({doluSaat} arasında başka bir randevusu bulunuyor).");
        }

        var hayvanCakisma = ayniGunRandevular.FirstOrDefault(r =>
            r.EvcilHayvanId == evcilHayvanId &&
            baslangic < r.RandevuTarihi.AddMinutes(r.SureDakika) &&
            bitis > r.RandevuTarihi);

        if (hayvanCakisma != null)
            return (false, $"{hayvan.Ad} için aynı saat aralığında başka bir randevu zaten kayıtlı.");

        return (true, string.Empty);
    }

    private static bool SaatAraligiCoz(string metin, out TimeSpan baslangic, out TimeSpan bitis)
    {
        baslangic = new TimeSpan(9, 0, 0);
        bitis = new TimeSpan(17, 30, 0);

        var parcalar = metin.Split('-', StringSplitOptions.TrimEntries);
        return parcalar.Length == 2 &&
               TimeSpan.TryParse(parcalar[0], out baslangic) &&
               TimeSpan.TryParse(parcalar[1], out bitis);
    }
}