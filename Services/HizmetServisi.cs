using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class HizmetServisi : IHizmetServisi
{
    private static readonly List<string> _sabitKategoriler = new()
    {
        "Muayene ve Teşhis",
        "Aşı ve Koruma",
        "Cerrahi",
        "Bakım ve Hijyen"
    };

    // Hafta 9: Suzme, siralama, gruplama ve sayfalamayi gosterebilmek icin 11 ornek hizmet
    private static readonly List<Hizmet> _hizmetler = new()
    {
        new Hizmet
        {
            Id = 1,
            Ad = "Genel Muayene",
            Kategori = "Muayene ve Teşhis",
            Aciklama = "Evcil hayvanınızın genel sağlık kontrolü, kilo takibi ve fiziksel muayenesi.",
            SureDakika = 30,
            Ucret = 750,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 2,
            Ad = "Karma Aşı Uygulaması",
            Kategori = "Aşı ve Koruma",
            Aciklama = "Kedi ve köpekler için koruyucu karma aşı uygulaması ve aşı takvimi planlaması.",
            SureDakika = 20,
            Ucret = 900,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 3,
            Ad = "Kısırlaştırma Operasyonu",
            Kategori = "Cerrahi",
            Aciklama = "Anestezi altında cerrahi kısırlaştırma işlemi ve operasyon sonrası ilk kontrol.",
            SureDakika = 90,
            Ucret = 4500,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 4,
            Ad = "Diş Taşları Temizliği",
            Kategori = "Bakım ve Hijyen",
            Aciklama = "Ağız ve diş sağlığı kontrolü ile ultrasonik diş taşı temizliği.",
            SureDakika = 45,
            Ucret = 2000,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 5,
            Ad = "Tıraş ve Genel Bakım",
            Kategori = "Bakım ve Hijyen",
            Aciklama = "Tüy bakımı, makas veya makine tıraşı, tırnak kesimi ve kulak temizliği.",
            SureDakika = 60,
            Ucret = 1100,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 6,
            Ad = "İç ve Dış Parazit Uygulaması",
            Kategori = "Aşı ve Koruma",
            Aciklama = "Mevsimsel iç ve dış parazit damla veya tablet uygulaması.",
            SureDakika = 15,
            Ucret = 650,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 7,
            Ad = "Kuduz Aşısı Uygulaması",
            Kategori = "Aşı ve Koruma",
            Aciklama = "Yıllık zorunlu kuduz aşısı uygulaması ve resmi kayıt işlemi.",
            SureDakika = 20,
            Ucret = 750,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 8,
            Ad = "Mikroçip ve Pasaport Kaydı",
            Kategori = "Aşı ve Koruma",
            Aciklama = "Deri altı mikroçip yerleştirilmesi ve evcil hayvan kimlik belgesi düzenlenmesi.",
            SureDakika = 20,
            Ucret = 900,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 9,
            Ad = "Kan ve Biyokimya Tahlili",
            Kategori = "Muayene ve Teşhis",
            Aciklama = "Tam kan sayımı (hemogram) ve temel organ fonksiyonlarını ölçen biyokimya analizi.",
            SureDakika = 35,
            Ucret = 1400,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 10,
            Ad = "Ultrason ve Röntgen Çekimi",
            Kategori = "Muayene ve Teşhis",
            Aciklama = "Batın ultrasonografisi ve dijital röntgen görüntüleme hizmeti.",
            SureDakika = 40,
            Ucret = 1850,
            AktifMi = true
        },
        new Hizmet
        {
            Id = 11,
            Ad = "Yumuşak Doku ve Yara Cerrahisi",
            Kategori = "Cerrahi",
            Aciklama = "Kesik, apse veya deri altı kitlelerinin lokal ya da genel anestezi ile operasyonu.",
            SureDakika = 75,
            Ucret = 3600,
            AktifMi = true
        }
    };

    public List<Hizmet> HepsiniGetir()
    {
        return _hizmetler;
    }

    public List<string> KategorileriGetir()
    {
        return _sabitKategoriler
            .Union(_hizmetler.Select(h => h.Kategori))
            .Distinct()
            .OrderBy(k => k)
            .ToList();
    }

    public Hizmet? IdIleGetir(int id)
    {
        return _hizmetler.FirstOrDefault(h => h.Id == id);
    }

    public void Ekle(Hizmet yeniHizmet)
    {
        var yeniId = _hizmetler.Any() ? _hizmetler.Max(h => h.Id) + 1 : 1;
        yeniHizmet.Id = yeniId;
        _hizmetler.Add(yeniHizmet);
    }
}
