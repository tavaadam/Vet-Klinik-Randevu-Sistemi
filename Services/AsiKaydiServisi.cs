using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class AsiKaydiServisi : IAsiKaydiServisi
{
    private static readonly List<AsiKaydi> _asilar = new()
    {
        new AsiKaydi
        {
            Id = 1,
            EvcilHayvanId = 1,
            EvcilHayvanAdi = "Pamuk",
            AsiAdi = "Kedi Karma Aşısı (1. Doz)",
            YapildigiTarih = DateTime.Today.AddMonths(-6),
            SonrakiDozTarihi = DateTime.Today.AddMonths(6),
            Notlar = "Herhangi bir yan etki gözlenmedi."
        },
        new AsiKaydi
        {
            Id = 2,
            EvcilHayvanId = 1,
            EvcilHayvanAdi = "Pamuk",
            AsiAdi = "Kuduz Aşısı",
            YapildigiTarih = DateTime.Today.AddMonths(-11),
            SonrakiDozTarihi = DateTime.Today.AddMonths(1),
            Notlar = "Yıllık tekrar dozu yaklaşıyor."
        },
        new AsiKaydi
        {
            Id = 3,
            EvcilHayvanId = 2,
            EvcilHayvanAdi = "Karabaş",
            AsiAdi = "Köpek Karma Aşısı",
            YapildigiTarih = DateTime.Today.AddMonths(-4),
            SonrakiDozTarihi = DateTime.Today.AddMonths(8),
            Notlar = "Genel kontrol ile birlikte uygulandı."
        }
    };

    public List<AsiKaydi> HepsiniGetir()
    {
        return _asilar
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToList();
    }

    public List<AsiKaydi> HayvanaGoreGetir(int evcilHayvanId)
    {
        return _asilar
            .Where(a => a.EvcilHayvanId == evcilHayvanId)
            .OrderBy(a => a.SonrakiDozTarihi)
            .ToList();
    }

    public void Ekle(AsiKaydi yeniAsi)
    {
        var yeniId = _asilar.Count > 0 ? _asilar.Max(a => a.Id) + 1 : 1;
        yeniAsi.Id = yeniId;
        _asilar.Add(yeniAsi);
    }
}
