using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class HizmetServisi : IHizmetServisi
{
    private static readonly List<Hizmet> _hizmetler = new()
    {
        new Hizmet
        {
            Id = 1,
            Ad = "Genel Muayene",
            Aciklama = "Evcil hayvanınızın genel sağlık kontrolü, kilo takibi ve fiziksel muayenesi.",
            SureDakika = 30,
            Ucret = 750
        },
        new Hizmet
        {
            Id = 2,
            Ad = "Karma Aşı Uygulaması",
            Aciklama = "Kedi ve köpekler için koruyucu aşı uygulaması ve aşı takvimi planlaması.",
            SureDakika = 20,
            Ucret = 900
        },
        new Hizmet
        {
            Id = 3,
            Ad = "Kısırlaştırma Operasyonu",
            Aciklama = "Anestezi altında cerrahi kısırlaştırma işlemi ve operasyon sonrası ilk kontrol.",
            SureDakika = 90,
            Ucret = 4500
        },
        new Hizmet
        {
            Id = 4,
            Ad = "Diş Taşları Temizliği",
            Aciklama = "Ağız ve diş sağlığı kontrolü ile ultrasonik diş taşı temizliği.",
            SureDakika = 45,
            Ucret = 2000
        },
        new Hizmet
        {
            Id = 5,
            Ad = "Tıraş ve Genel Bakım",
            Aciklama = "Tüy bakımı, makas veya makine tıraşı, tırnak kesimi ve kulak temizliği.",
            SureDakika = 60,
            Ucret = 1100
        }
    };

    public List<Hizmet> HepsiniGetir()
    {
        return _hizmetler;
    }

    public Hizmet? IdIleGetir(int id)
    {
        return _hizmetler.FirstOrDefault(h => h.Id == id);
    }
}
