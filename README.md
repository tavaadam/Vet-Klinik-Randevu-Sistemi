# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

* **B241200005**
* **Ömer Faruk Arda**
* https://github.com/tavaadam/Vet-Klinik-Randevu-Sistemi



## Proje Hakkında

Web Programlama dersi dönem projesi kapsamında ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen Veteriner Kliniği Randevu ve Hasta Takip Sistemidir. Uygulama üzerinden klinik hizmetleri ve veteriner hekimler yönetilecek, hayvan sahipleri evcil hayvanlarının aşı takibini yapıp uygun saatlere randevu oluşturabilecektir. İlerleyen haftalarda sisteme REST API raporlama modülü ve MCP sunucusu eklenecektir.

## Kullanılan Teknolojiler

* ASP.NET Core MVC (.NET 10.0 LTS)
* C# \& LINQ
* Entity Framework Core 10 (Code First, Migration) \& SQLite
* Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Haftalık İlerleme

### Hafta 1

* Proje GitHub deposu açıldı ve `.gitignore` yapılandırması eklendi.
* `.NET 10.0` üzerinde ASP.NET Core MVC temel proje iskeleti (`Controllers`, `Models`, `Views`, `wwwroot`, `Program.cs`) oluşturuldu.
* Ana sayfa ve genel şablon (`\\\\\\\\\\\\\\\_Layout.cshtml`) veteriner kliniği konseptine uygun olarak düzenlendi.

### Hafta 2

* Klinik hizmetleri için ilk model sınıfı (`Hizmet`) eklendi.
* `HizmetController` ve `VeterinerController` oluşturularak `Index`, `Detay` ve `Ara` action metotları yazıldı.
* Varsayılan route yapısına `{id:int?}` kısıtı eklendi ve `Program.cs` içerisine istek/yanıt durumunu konsola yazdıran loglama middleware'i tanımlandı.
* Dependency Injection (`AddScoped`) kullanılarak `IHizmetServisi` ve `HizmetServisi` katmanı projeye dahil edildi.

### Hafta 3

* Controller metotlarındaki düz metin (`Content`) çıktıları güçlü tipli (`@model`) Razor görünümlerine (`.cshtml`) dönüştürüldü.
* Veteriner hekimler için `Veteriner` modeli ile `IVeterinerServisi` ve `VeterinerServisi` oluşturularak `AddScoped` ile kaydedildi.
* Tekrar eden hizmet kartları için `\\\\\\\\\\\\\\\_HizmetKart.cshtml` Partial View şablonu hazırlandı ve Ana Sayfa, Hizmet Listesi ve Arama sayfalarında ortak kullanıldı.
* Kendi verisini servis katmanından çeken `KlinikOzetViewComponent` yazılarak `\\\\\\\\\\\\\\\_Layout.cshtml` alt bilgi alanına (`<vc:klinik-ozet />`) eklendi.

### Hafta 4

* Evcil hayvan kayıtları için `EvcilHayvan` modeli, `IEvcilHayvanServisi` / `EvcilHayvanServisi` ve `EvcilHayvanController` eklendi.
* Over-posting (mass assignment) güvenlik açığını önlemek amacıyla form işlemleri için ayrı ViewModel sınıfları (`HizmetEkleViewModel`, `VeterinerEkleViewModel`, `EvcilHayvanEkleViewModel`) oluşturuldu.
* Hizmet, Veteriner ve Evcil Hayvan modüllerine `\\\\\\\\\\\\\\\[HttpGet]` / `\\\\\\\\\\\\\\\[HttpPost]` form çiftleri, `ModelState.IsValid` kontrolü ve **Post-Redirect-Get (PRG)** deseni uygulandı.
* Yönlendirme (`RedirectToAction`) sonrasında kullanıcıya tek seferlik işlem bildirimi göstermek için `TempData` (ve `TempData.Peek`), sayfa içi yardımcı bilgiler için `ViewData` / `ViewBag` ve sorgu filtrelemesi için `\\\\\\\\\\\\\\\[FromQuery]` kullanıldı.

### Hafta 5

* Hafta 4'te elle kurulan tüm HTML formları ve bağlantılar Tag Helper yapısına (`asp-controller`, `asp-action`, `asp-route-\\\\\\\\\\\\\\\*`, `asp-for`, `asp-items`) dönüştürüldü.
* ViewModel sınıflarına `\\\\\\\\\\\\\\\[Display]` ve `\\\\\\\\\\\\\\\[DataType]` öznitelikleri eklendi; doğrulama yer tutucuları (`asp-validation-for`, `asp-validation-summary`) formlara yerleştirildi.
* CSRF saldırılarına karşı tüm `POST` formlarında otomatik anti-forgery token üretimi sağlandı ve `\\\\\\\\\\\\\\\[HttpPost]` metotlarına `\\\\\\\\\\\\\\\[ValidateAntiForgeryToken]` eklendi.
* Evcil hayvanların aşı geçmişi ve gelecek doz takibi için `AsiKaydi` modülü (`SelectList` ile hayvan seçimi destekli) sisteme dahil edildi.
* Sayfa düzeyinde `<environment>` ve `<cache>` Tag Helper'ları kullanıldı; ayrıca `TagHelpers/` klasörü altında özel `<ucret>` ve `<klinik-eposta>` Tag Helper sınıfları yazıldı.

### Hafta 6

* ViewModel sınıflarına `DataAnnotations` doğrulama kuralları (`\\\\\\\\\\\\\\\[Required]`, `\\\\\\\\\\\\\\\[StringLength]`, `\\\\\\\\\\\\\\\[Range]`, `\\\\\\\\\\\\\\\[EmailAddress]`, `\\\\\\\\\\\\\\\[Compare]`, `\\\\\\\\\\\\\\\[RegularExpression]`) ve Türkçe `ErrorMessage` mesajları eklendi; zorunlu değer tipleri (`int?`, `decimal?`, `DateTime?`) nullable yapılarak bağlama hataları önlendi.
* Özel doğrulama kuralları için `Validation/` klasöründe `BuyukHarfleBaslarAttribute` ve `GecmisTarihAttribute` sınıfları yazıldı; çoklu alan kontrolü için `IValidatableObject` (`AsiKaydiEkleViewModel` ve `HizmetEkleViewModel`) uygulandı.
* Controller `POST` metotlarında mükerrer kayıt kontrolleri `ModelState.AddModelError` ile kanonik `ModelState.IsValid` yapısına taşındı.
* Tüm form sayfalarında `\\\\\\\\\\\\\\\_ValidationScriptsPartial` ile istemci tarafı doğrulama (jQuery Validation + Unobtrusive) etkinleştirildi; Türkçe ondalık sayı uyumu için `Program.cs` içerisine `tr-TR` kültür ayarı (`UseRequestLocalization`) ve `wwwroot/js/dogrulama-tr.js` eklendi.

### Hafta 7

* `Program.cs` içerisine `AddDistributedMemoryCache`, `AddSession` (`IdleTimeout = 20 dk`, `HttpOnly`, `SameSite = Lax`) ve `UseSession` middleware yapılandırması eklendi.
* İncelenen son klinik hizmetini hatırlamak (`SonIncelenenHizmet`) ve açık/koyu görünüm tercihini saklamak (`Tema`) için `CookieOptions` ile kalıcı Cookie yazma, `int.TryParse` ile güvenli okuma ve `Response.Cookies.Delete` ile silme işlemleri uygulandı.
* Session üzerinde karmaşık nesne listesi saklayabilmek için `SessionUzantilari` (`NesneYaz<T>` ve `NesneOku<T>`) JSON serileştirme metotları yazıldı.
* Randevu öncesi seçilen işlemleri tutan **Hizmet Planlama Sepeti** (`SepetSatiri`, `SepetController`) ve üst menüde anlık adet gösteren `SepetRozetiViewComponent` (`<vc:sepet-rozeti />`) geliştirildi.
* Yetki bilgisinin istemci tarafında (Cookie) tutulmasının oluşturacağı güvenlik açığını önlemek amacıyla geçici aktif rol bilgisi (`Uye` / `Veteriner`) sunucu tarafında `Session` üzerinde tutuldu (`OturumController`) ve hasta kayıt onaylama işleminde sunucu kontrolü yapıldı.

### Hafta 8

* Klinik hizmetlerine `Kategori` alanı eklendi ve gruplama/sayfalama senaryolarını test edebilmek için örnek veri kümesi 11 hizmete çıkarıldı.
* Hizmet listeleme ekranına (`HizmetController.Index` ve `HizmetListeViewModel`) adım adım ertelenmiş çalıştırma (`IEnumerable<Hizmet>`) ile kategori/kelime süzme (`Where`), çok ölçütlü sıralama (`OrderBy`, `OrderByDescending`, `ThenBy`) ve güvenli sayfalama (`Count`, `Math.Clamp`, `Skip`, `Take`, `ToList`) eklendi.
* Hizmet detay sayfasının altına aynı kategorideki en uygun fiyatlı ilk 3 alternatif hizmeti getiren (`Where` + `OrderBy` + `Take(3)` + `ToList()`) benzer hizmetler bölümü eklendi.
* Toplama ve gruplama operatörlerini (`Count`, `Sum`, `Average`, `Min`, `Max`, `Any`, `All`, `GroupBy`, `Distinct`) hem **method syntax** hem **query syntax** ile kullanan Klinik İstatistikleri ekranı (`/Hizmet/Istatistik`) oluşturuldu.
* Türkçe karakter (`İ`/`i`, `I`/`ı`) aramalarında doğru sonuç almak için metin filtreleri `StringComparison.CurrentCultureIgnoreCase` olarak güncellendi.

### Hafta 9

* Projeye `.NET 10` uyumlu `Microsoft.EntityFrameworkCore.Sqlite`, `Design` ve `Tools` (`10.0.15`) paketleri eklendi; `appsettings.json` içerisine SQLite bağlantı dizesi tanımlandı ve `Program.cs` üzerinde `AddDbContext<VetKlinikContext>` kaydı yapıldı.
* Entity sınıflarına şema öznitelikleri (`\\\\\\\\\\\\\\\[Key]`, `\\\\\\\\\\\\\\\[Required]`, `\\\\\\\\\\\\\\\[MaxLength]`, `\\\\\\\\\\\\\\\[NotMapped]`, `\\\\\\\\\\\\\\\[Index(..., IsUnique = true)]`) eklendi.
* Bellekteki statik listeler kaldırılarak `Data/VetKlinikContext.cs` içerisine `DbSet` tabloları (`Hizmetler`, `Veterinerler`, `EvcilHayvanlar`, `AsiKayitlari`) ve `OnModelCreating` / `HasData` başlangıç (seed) verileri taşındı; ilk Code First migration (`Ilk`) üretildi.
* `Hizmet`, `Veteriner`, `EvcilHayvan` ve `AsiKaydi` modüllerinin tamamında `ToList`, `Find`, `Add`, `Remove`, `SaveChanges` ve EF Core **Change Tracking** (`Update()` çağırmadan özellik güncelleme) ile iki adımlı (`GET` onay + `POST` `\\\\\\\\\\\\\\\[ActionName("Sil")]`) tam **CRUD** işlemleri tamamlandı.

### Hafta 10

\- Hizmet kategorileri için `Kategori` entity sınıfı ve `Kategoriler` tablosu oluşturularak `Kategori` - `Hizmet` ve `EvcilHayvan` - `AsiKaydi` bire-çok ilişkileri (`Iliskiler` migration) kuruldu.

\- İlişkili veriler `Include` ile yüklendi; liste, filtreleme, sıralama, sayfalama ve istatistik sorguları `IQueryable<T>` üzerinden veritabanına taşındı.

\- Tüm servis, ViewComponent ve Controller metotları `async` / `await` yapısına geçirildi.

\- `ASP.NET Core Identity` entegre edilerek `Admin`, `Veteriner` ve `Uye` rolleri, giriş/kayıt ekranları ve `AdminController` yönetim paneli eklendi.

\- Üyelerin yalnızca kendi evcil hayvan ve aşı kayıtlarına erişebilmesi (IDOR koruması) ve yetkisiz işlem butonlarının rol bazlı gizlenmesi sağlandı.

\- Üst menü ve açık/koyu tema görünümü Bootstrap 5.3 tema yapısına uygun olarak yenilendi.

\- Hekim-hizmet eşleşmeleri için `VeterinerHizmet` çoka-çok tablosu ve `Randevu` modülü (`RandevuModulu` migration) oluşturuldu.

\- Hekim çalışma saatleri ve hizmet süresini (`SureDakika`) dikkate alan çakışma kontrolü, randevu onay/red akışı ve muayene notu girişi eklendi.



\## Proje Tamamlama Geliştirmeleri



\- `ASP.NET Core Identity` ile `Admin`, `Veteriner` ve `Uye` rolleri, yönetim paneli ve kayıt sahipliği (IDOR) kontrolleri eklendi.

\- Hekim-hizmet eşleşmeleri (`VeterinerHizmet`), hizmet süresini dikkate alan çakışma kontrolü, randevu onay/red akışı ve muayene notu girişini içeren `Randevu` modülü geliştirildi.

\- DTO döndüren LINQ tabanlı `KlinikApiController` (`/api/klinik/...`) REST API uçları ve aynı servis katmanını kullanan Bearer anahtar korumalı `/mcp` sunucusu (`uygun\_saatler`, `asi\_takvimi`, `randevu\_olustur`) sisteme dahil edildi.

