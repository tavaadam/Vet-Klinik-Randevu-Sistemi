# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

* **B241200005**
* **Ömer Faruk Arda**
* https://github.com/tavaadam/Vet-Klinik-Randevu-Sistemi

## Proje Hakkında

Web Programlama dersi dönem projesi kapsamında ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen Veteriner Kliniği Randevu ve Hasta Takip Sistemidir. Uygulama üzerinden klinik hizmetleri ve veteriner hekimler yönetilecek, hayvan sahipleri evcil hayvanlarının aşı takibini yapıp uygun saatlere randevu oluşturabilecektir. İlerleyen haftalarda sisteme REST API raporlama modülü ve MCP sunucusu eklenecektir.

## Kullanılan Teknolojiler

* ASP.NET Core MVC (.NET 10.0 LTS)
* C#
* Entity Framework Core \& SQLite
* Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Haftalık İlerleme

### Hafta 1

* Proje GitHub deposu açıldı ve `.gitignore` yapılandırması eklendi.
* `.NET 10.0` üzerinde ASP.NET Core MVC temel proje iskeleti (`Controllers`, `Models`, `Views`, `wwwroot`, `Program.cs`) oluşturuldu.
* Ana sayfa ve genel şablon (`\_Layout.cshtml`) veteriner kliniği konseptine uygun olarak düzenlendi.

### Hafta 2

* Klinik hizmetleri için ilk model sınıfı (`Hizmet`) eklendi.
* `HizmetController` ve `VeterinerController` oluşturularak `Index`, `Detay` ve `Ara` action metotları yazıldı.
* Varsayılan route yapısına `{id:int?}` kısıtı eklendi ve `Program.cs` içerisine istek/yanıt durumunu konsola yazdıran loglama middleware'i tanımlandı.
* Dependency Injection (`AddScoped`) kullanılarak `IHizmetServisi` ve `HizmetServisi` katmanı projeye dahil edildi.

### Hafta 3

* Controller metotlarındaki düz metin (`Content`) çıktıları güçlü tipli (`@model`) Razor görünümlerine (`.cshtml`) dönüştürüldü.
* Veteriner hekimler için `Veteriner` modeli ile `IVeterinerServisi` ve `VeterinerServisi` oluşturularak `AddScoped` ile kaydedildi.
* Tekrar eden hizmet kartları için `\_HizmetKart.cshtml` Partial View şablonu hazırlandı ve Ana Sayfa, Hizmet Listesi ve Arama sayfalarında ortak kullanıldı.
* Kendi verisini servis katmanından çeken `KlinikOzetViewComponent` yazılarak `\_Layout.cshtml` alt bilgi alanına (`<vc:klinik-ozet />`) eklendi.

### Hafta 4

* Evcil hayvan kayıtları için `EvcilHayvan` modeli, `IEvcilHayvanServisi` / `EvcilHayvanServisi` ve `EvcilHayvanController` eklendi.
* Over-posting (mass assignment) güvenlik açığını önlemek amacıyla form işlemleri için ayrı ViewModel sınıfları (`HizmetEkleViewModel`, `VeterinerEkleViewModel`, `EvcilHayvanEkleViewModel`) oluşturuldu.
* Hizmet, Veteriner ve Evcil Hayvan modüllerine `\[HttpGet]` / `\[HttpPost]` form çiftleri, `ModelState.IsValid` kontrolü ve **Post-Redirect-Get (PRG)** deseni uygulandı.
* Yönlendirme (`RedirectToAction`) sonrasında kullanıcıya tek seferlik işlem bildirimi göstermek için `TempData` (ve `TempData.Peek`), sayfa içi yardımcı bilgiler için `ViewData` / `ViewBag` ve sorgu filtrelemesi için `\[FromQuery]` kullanıldı.

