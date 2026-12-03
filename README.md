# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:** [Öğrenci Numaranızı Yazın]
- **Adı Soyadı:** [Adınızı Soyadınızı Yazın]
- **Ders Grubu:** [Ders Grubunuzu Yazın]
- **GitHub Bağlantısı:** https://github.com/tavaadam/Vet-Klinik-Randevu-Sistemi

## Proje Hakkında

Web Programlama dersi dönem projesi kapsamında ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen Veteriner Kliniği Randevu ve Hasta Takip Sistemidir. Uygulama üzerinden klinik hizmetleri ve veteriner hekimler yönetilecek, hayvan sahipleri evcil hayvanlarının aşı takibini yapıp uygun saatlere randevu oluşturabilecektir. İlerleyen haftalarda sisteme REST API raporlama modülü ve MCP sunucusu eklenecektir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10.0 LTS)
- C#
- Entity Framework Core & SQLite
- Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Haftalık İlerleme

### Hafta 1
- Proje GitHub deposu açıldı ve `.gitignore` yapılandırması eklendi.
- `.NET 10.0` üzerinde ASP.NET Core MVC temel proje iskeleti (`Controllers`, `Models`, `Views`, `wwwroot`, `Program.cs`) oluşturuldu.
- Ana sayfa ve genel şablon (`_Layout.cshtml`) veteriner kliniği konseptine uygun olarak düzenlendi.

### Hafta 2
- Klinik hizmetleri için ilk model sınıfı (`Hizmet`) eklendi.
- `HizmetController` ve `VeterinerController` oluşturularak `Index`, `Detay` ve `Ara` action metotları yazıldı.
- Varsayılan route yapısına `{id:int?}` kısıtı eklendi ve `Program.cs` içerisine istek/yanıt durumunu konsola yazdıran loglama middleware'i tanımlandı.
- Dependency Injection (`AddScoped`) kullanılarak `IHizmetServisi` ve `HizmetServisi` katmanı projeye dahil edildi.
