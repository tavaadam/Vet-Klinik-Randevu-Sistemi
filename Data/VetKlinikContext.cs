using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Data;

public class VetKlinikContext : DbContext
{
    public VetKlinikContext(DbContextOptions<VetKlinikContext> options)
        : base(options)
    {
    }

    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Genel Muayene", Kategori = "Muayene ve Teşhis", Aciklama = "Evcil hayvanınızın genel sağlık kontrolü, kilo takibi ve fiziksel muayenesi.", SureDakika = 30, Ucret = 750m, AktifMi = true },
            new Hizmet { Id = 2, Ad = "Karma Aşı Uygulaması", Kategori = "Aşı ve Koruma", Aciklama = "Kedi ve köpekler için koruyucu karma aşı uygulaması ve aşı takvimi planlaması.", SureDakika = 20, Ucret = 900m, AktifMi = true },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma Operasyonu", Kategori = "Cerrahi", Aciklama = "Anestezi altında cerrahi kısırlaştırma işlemi ve operasyon sonrası ilk kontrol.", SureDakika = 90, Ucret = 4500m, AktifMi = true },
            new Hizmet { Id = 4, Ad = "Diş Taşları Temizliği", Kategori = "Bakım ve Hijyen", Aciklama = "Ağız ve diş sağlığı kontrolü ile ultrasonik diş taşı temizliği.", SureDakika = 45, Ucret = 2000m, AktifMi = true },
            new Hizmet { Id = 5, Ad = "Tıraş ve Genel Bakım", Kategori = "Bakım ve Hijyen", Aciklama = "Tüy bakımı, makas veya makine tıraşı, tırnak kesimi ve kulak temizliği.", SureDakika = 60, Ucret = 1100m, AktifMi = true },
            new Hizmet { Id = 6, Ad = "İç ve Dış Parazit Uygulaması", Kategori = "Aşı ve Koruma", Aciklama = "Mevsimsel iç ve dış parazit damla veya tablet uygulaması.", SureDakika = 15, Ucret = 650m, AktifMi = true },
            new Hizmet { Id = 7, Ad = "Kuduz Aşısı Uygulaması", Kategori = "Aşı ve Koruma", Aciklama = "Yıllık zorunlu kuduz aşısı uygulaması ve resmi kayıt işlemi.", SureDakika = 20, Ucret = 750m, AktifMi = true },
            new Hizmet { Id = 8, Ad = "Mikroçip ve Pasaport Kaydı", Kategori = "Aşı ve Koruma", Aciklama = "Deri altı mikroçip yerleştirilmesi ve evcil hayvan kimlik belgesi düzenlenmesi.", SureDakika = 20, Ucret = 900m, AktifMi = true },
            new Hizmet { Id = 9, Ad = "Kan ve Biyokimya Tahlili", Kategori = "Muayene ve Teşhis", Aciklama = "Tam kan sayımı (hemogram) ve temel organ fonksiyonlarını ölçen biyokimya analizi.", SureDakika = 35, Ucret = 1400m, AktifMi = true },
            new Hizmet { Id = 10, Ad = "Ultrason ve Röntgen Çekimi", Kategori = "Muayene ve Teşhis", Aciklama = "Batın ultrasonografisi ve dijital röntgen görüntüleme hizmeti.", SureDakika = 40, Ucret = 1850m, AktifMi = true },
            new Hizmet { Id = 11, Ad = "Yumuşak Doku ve Yara Cerrahisi", Kategori = "Cerrahi", Aciklama = "Kesik, apse veya deri altı kitlelerinin lokal ya da genel anestezi ile operasyonu.", SureDakika = 75, Ucret = 3600m, AktifMi = true }
        );

        modelBuilder.Entity<Veteriner>().HasData(
            new Veteriner { Id = 1, AdSoyad = "Dr. Ahmet Yılmaz", Uzmanlik = "Cerrahi ve Küçük Hayvan", Eposta = "ahmet.yilmaz@pativeteriner.com", CalismaSaatleri = "09:00 - 17:00", DeneyimYili = 9, BugunMusaitMi = true },
            new Veteriner { Id = 2, AdSoyad = "Dr. Zeynep Kaya", Uzmanlik = "Dahiliye ve Aşılama", Eposta = "zeynep.kaya@pativeteriner.com", CalismaSaatleri = "09:30 - 18:00", DeneyimYili = 6, BugunMusaitMi = true },
            new Veteriner { Id = 3, AdSoyad = "Dr. Murat Demir", Uzmanlik = "Dermatoloji ve Egzotik Hayvan", Eposta = "murat.demir@pativeteriner.com", CalismaSaatleri = "10:00 - 18:30", DeneyimYili = 5, BugunMusaitMi = false }
        );

        modelBuilder.Entity<EvcilHayvan>().HasData(
            new EvcilHayvan { Id = 1, Ad = "Pamuk", Tur = "Kedi", Irk = "Tekir", DogumTarihi = new DateTime(2023, 4, 15), Kilo = 4.2m, SahipAdSoyad = "Ayşe Demir", SahipTelefon = "05321234567", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 2, Ad = "Karabaş", Tur = "Köpek", Irk = "Golden Retriever", DogumTarihi = new DateTime(2021, 9, 10), Kilo = 28.5m, SahipAdSoyad = "Mehmet Çelik", SahipTelefon = "05439876543", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 3, Ad = "Limon", Tur = "Kuş", Irk = "Muhabbet Kuşu", DogumTarihi = new DateTime(2024, 2, 20), Kilo = 0.1m, SahipAdSoyad = "Elif Şahin", SahipTelefon = null, KlinikOnayliMi = false },
            new EvcilHayvan { Id = 4, Ad = "Duman", Tur = "Kedi", Irk = "British Shorthair", DogumTarihi = new DateTime(2022, 11, 5), Kilo = 5.4m, SahipAdSoyad = "Ayşe Demir", SahipTelefon = "05321234567", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 5, Ad = "Tarçın", Tur = "Köpek", Irk = "Cocker", DogumTarihi = new DateTime(2023, 1, 25), Kilo = 13.8m, SahipAdSoyad = "Caner Aydın", SahipTelefon = "05551112233", KlinikOnayliMi = true }
        );

        modelBuilder.Entity<AsiKaydi>().HasData(
            new AsiKaydi { Id = 1, EvcilHayvanId = 1, EvcilHayvanAdi = "Pamuk", AsiAdi = "Kedi Karma Aşısı (1. Doz)", YapildigiTarih = new DateTime(2026, 6, 15), SonrakiDozTarihi = new DateTime(2027, 6, 15), Notlar = "Herhangi bir yan etki gözlenmedi." },
            new AsiKaydi { Id = 2, EvcilHayvanId = 1, EvcilHayvanAdi = "Pamuk", AsiAdi = "Kuduz Aşısı", YapildigiTarih = new DateTime(2026, 1, 5), SonrakiDozTarihi = new DateTime(2027, 1, 5), Notlar = "Yıllık tekrar dozu yaklaşıyor." },
            new AsiKaydi { Id = 3, EvcilHayvanId = 2, EvcilHayvanAdi = "Karabaş", AsiAdi = "Köpek Karma Aşısı", YapildigiTarih = new DateTime(2026, 8, 10), SonrakiDozTarihi = new DateTime(2027, 8, 10), Notlar = "Genel kontrol ile birlikte uygulandı." }
        );
    }
}
