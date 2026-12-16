using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Data;

public class VetKlinikContext : IdentityDbContext<UygulamaKullanici>
{
    public VetKlinikContext(DbContextOptions<VetKlinikContext> options)
        : base(options)
    {
    }

    public DbSet<Kategori> Kategoriler { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<VeterinerHizmet> VeterinerHizmetler { get; set; }
    public DbSet<Randevu> Randevular { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Hizmet>()
            .HasOne(h => h.Kategori)
            .WithMany(k => k.Hizmetler)
            .HasForeignKey(h => h.KategoriId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AsiKaydi>()
            .HasOne(a => a.EvcilHayvan)
            .WithMany(e => e.AsiKayitlari)
            .HasForeignKey(a => a.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VeterinerHizmet>()
            .HasKey(vh => new { vh.VeterinerId, vh.HizmetId });

        modelBuilder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.Veteriner)
            .WithMany(v => v.VeterinerHizmetler)
            .HasForeignKey(vh => vh.VeterinerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.Hizmet)
            .WithMany(h => h.VeterinerHizmetler)
            .HasForeignKey(vh => vh.HizmetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.EvcilHayvan)
            .WithMany(e => e.Randevular)
            .HasForeignKey(r => r.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Veteriner)
            .WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Kategori>().HasData(
            new Kategori { Id = 1, Ad = "Muayene ve Teşhis" },
            new Kategori { Id = 2, Ad = "Aşı ve Koruma" },
            new Kategori { Id = 3, Ad = "Cerrahi" },
            new Kategori { Id = 4, Ad = "Bakım ve Hijyen" }
        );

        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "Genel Muayene", KategoriId = 1, Aciklama = "Evcil hayvanınızın genel sağlık kontrolü, kilo takibi ve fiziksel muayenesi.", SureDakika = 30, Ucret = 750m, AktifMi = true },
            new Hizmet { Id = 2, Ad = "Karma Aşı Uygulaması", KategoriId = 2, Aciklama = "Kedi ve köpekler için koruyucu karma aşı uygulaması ve aşı takvimi planlaması.", SureDakika = 20, Ucret = 900m, AktifMi = true },
            new Hizmet { Id = 3, Ad = "Kısırlaştırma Operasyonu", KategoriId = 3, Aciklama = "Anestezi altında cerrahi kısırlaştırma işlemi ve operasyon sonrası ilk kontrol.", SureDakika = 90, Ucret = 4500m, AktifMi = true },
            new Hizmet { Id = 4, Ad = "Diş Taşları Temizliği", KategoriId = 4, Aciklama = "Ağız ve diş sağlığı kontrolü ile ultrasonik diş taşı temizliği.", SureDakika = 45, Ucret = 2000m, AktifMi = true },
            new Hizmet { Id = 5, Ad = "Tıraş ve Genel Bakım", KategoriId = 4, Aciklama = "Tüy bakımı, makas veya makine tıraşı, tırnak kesimi ve kulak temizliği.", SureDakika = 60, Ucret = 1100m, AktifMi = true },
            new Hizmet { Id = 6, Ad = "İç ve Dış Parazit Uygulaması", KategoriId = 2, Aciklama = "Mevsimsel iç ve dış parazit damla veya tablet uygulaması.", SureDakika = 15, Ucret = 650m, AktifMi = true },
            new Hizmet { Id = 7, Ad = "Kuduz Aşısı Uygulaması", KategoriId = 2, Aciklama = "Yıllık zorunlu kuduz aşısı uygulaması ve resmi kayıt işlemi.", SureDakika = 20, Ucret = 750m, AktifMi = true },
            new Hizmet { Id = 8, Ad = "Mikroçip ve Pasaport Kaydı", KategoriId = 2, Aciklama = "Deri altı mikroçip yerleştirilmesi ve evcil hayvan kimlik belgesi düzenlenmesi.", SureDakika = 20, Ucret = 900m, AktifMi = true },
            new Hizmet { Id = 9, Ad = "Kan ve Biyokimya Tahlili", KategoriId = 1, Aciklama = "Tam kan sayımı (hemogram) ve temel organ fonksiyonlarını ölçen biyokimya analizi.", SureDakika = 35, Ucret = 1400m, AktifMi = true },
            new Hizmet { Id = 10, Ad = "Ultrason ve Röntgen Çekimi", KategoriId = 1, Aciklama = "Batın ultrasonografisi ve dijital röntgen görüntüleme hizmeti.", SureDakika = 40, Ucret = 1850m, AktifMi = true },
            new Hizmet { Id = 11, Ad = "Yumuşak Doku ve Yara Cerrahisi", KategoriId = 3, Aciklama = "Kesik, apse veya deri altı kitlelerinin lokal ya da genel anestezi ile operasyonu.", SureDakika = 75, Ucret = 3600m, AktifMi = true }
        );

        modelBuilder.Entity<Veteriner>().HasData(
            new Veteriner { Id = 1, AdSoyad = "Dr. Ahmet Yılmaz", Uzmanlik = "Cerrahi ve Küçük Hayvan", Eposta = "ahmet.yilmaz@pativeteriner.com", CalismaSaatleri = "09:00 - 17:00", DeneyimYili = 9, BugunMusaitMi = true },
            new Veteriner { Id = 2, AdSoyad = "Dr. Zeynep Kaya", Uzmanlik = "Dahiliye ve Aşılama", Eposta = "zeynep.kaya@pativeteriner.com", CalismaSaatleri = "09:30 - 18:00", DeneyimYili = 6, BugunMusaitMi = true },
            new Veteriner { Id = 3, AdSoyad = "Dr. Murat Demir", Uzmanlik = "Dermatoloji ve Egzotik Hayvan", Eposta = "murat.demir@pativeteriner.com", CalismaSaatleri = "10:00 - 18:30", DeneyimYili = 5, BugunMusaitMi = false }
        );

        modelBuilder.Entity<VeterinerHizmet>().HasData(
            new VeterinerHizmet { VeterinerId = 1, HizmetId = 1 },
            new VeterinerHizmet { VeterinerId = 1, HizmetId = 3 },
            new VeterinerHizmet { VeterinerId = 1, HizmetId = 4 },
            new VeterinerHizmet { VeterinerId = 1, HizmetId = 10 },
            new VeterinerHizmet { VeterinerId = 1, HizmetId = 11 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 1 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 2 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 6 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 7 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 8 },
            new VeterinerHizmet { VeterinerId = 2, HizmetId = 9 },
            new VeterinerHizmet { VeterinerId = 3, HizmetId = 1 },
            new VeterinerHizmet { VeterinerId = 3, HizmetId = 2 },
            new VeterinerHizmet { VeterinerId = 3, HizmetId = 4 },
            new VeterinerHizmet { VeterinerId = 3, HizmetId = 5 },
            new VeterinerHizmet { VeterinerId = 3, HizmetId = 6 }
        );

        modelBuilder.Entity<EvcilHayvan>().HasData(
            new EvcilHayvan { Id = 1, Ad = "Pamuk", Tur = "Kedi", Irk = "Tekir", DogumTarihi = new DateTime(2023, 4, 15), Kilo = 4.2m, SahipAdSoyad = "Ayşe Demir", SahipTelefon = "05321234567", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 2, Ad = "Karabaş", Tur = "Köpek", Irk = "Golden Retriever", DogumTarihi = new DateTime(2021, 9, 10), Kilo = 28.5m, SahipAdSoyad = "Mehmet Çelik", SahipTelefon = "05439876543", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 3, Ad = "Limon", Tur = "Kuş", Irk = "Muhabbet Kuşu", DogumTarihi = new DateTime(2024, 2, 20), Kilo = 0.1m, SahipAdSoyad = "Elif Şahin", KlinikOnayliMi = false },
            new EvcilHayvan { Id = 4, Ad = "Duman", Tur = "Kedi", Irk = "British Shorthair", DogumTarihi = new DateTime(2022, 11, 5), Kilo = 5.4m, SahipAdSoyad = "Ayşe Demir", SahipTelefon = "05321234567", KlinikOnayliMi = true },
            new EvcilHayvan { Id = 5, Ad = "Tarçın", Tur = "Köpek", Irk = "Cocker", DogumTarihi = new DateTime(2023, 1, 25), Kilo = 13.8m, SahipAdSoyad = "Caner Aydın", SahipTelefon = "05551112233", KlinikOnayliMi = true }
        );

        modelBuilder.Entity<AsiKaydi>().HasData(
            new AsiKaydi { Id = 1, EvcilHayvanId = 1, AsiAdi = "Kedi Karma Aşısı (1. Doz)", YapildigiTarih = new DateTime(2026, 6, 15), SonrakiDozTarihi = new DateTime(2027, 6, 15), Notlar = "Herhangi bir yan etki gözlenmedi." },
            new AsiKaydi { Id = 2, EvcilHayvanId = 1, AsiAdi = "Kuduz Aşısı", YapildigiTarih = new DateTime(2026, 1, 5), SonrakiDozTarihi = new DateTime(2027, 1, 5), Notlar = "Yıllık tekrar dozu yaklaşıyor." },
            new AsiKaydi { Id = 3, EvcilHayvanId = 2, AsiAdi = "Köpek Karma Aşısı", YapildigiTarih = new DateTime(2026, 8, 10), SonrakiDozTarihi = new DateTime(2027, 8, 10), Notlar = "Genel kontrol ile birlikte uygulandı." }
        );
    }
}