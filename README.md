# \# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

# 

# \- \*\*Öğrenci Numarası:\*\* B241200005

# \- \*\*Adı Soyadı:\*\* Ömer Faruk Arda

# \- \*\*GitHub Bağlantısı:\*\* https://github.com/tavaadam/Vet-Klinik-Randevu-Sistemi

# 

# \## Proje Hakkında

# 

# Web Programlama dersi dönem projesi kapsamında ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen Veteriner Kliniği Randevu ve Hasta Takip Sistemidir. Uygulama üzerinden klinik hizmetleri ve veteriner hekimler yönetilmekte, hayvan sahipleri sisteme üye olarak evcil hayvanlarının aşı takibini yapıp uygun hekim saatlerine randevu oluşturabilmektedir. Uygulama ayrıca aynı servis katmanını kullanan DTO tabanlı bir REST API raporlama modülü ve yapay zekâ asistanlarının bağlanabildiği bir MCP sunucusu içermektedir.

# 

# \## Kullanılan Teknolojiler

# 

# \- ASP.NET Core MVC (.NET 10.0 LTS)

# \- C# \& LINQ

# \- Entity Framework Core 10 (Code First, Migration) \& SQLite

# \- ASP.NET Core Identity (Rol Bazlı Yetkilendirme)

# \- `ModelContextProtocol.AspNetCore` (MCP C# SDK)

# \- Bootstrap 5.3, HTML5, CSS3, JavaScript, jQuery

# 

# \## Haftalık İlerleme

# 

# \### Hafta 1

# \- Proje GitHub deposu açıldı ve `.gitignore` yapılandırması eklendi.

# \- `.NET 10.0` üzerinde ASP.NET Core MVC temel proje iskeleti (`Controllers`, `Models`, `Views`, `wwwroot`, `Program.cs`) oluşturuldu.

# \- Ana sayfa ve genel şablon (`\_Layout.cshtml`) veteriner kliniği konseptine uygun olarak düzenlendi.

# 

# \### Hafta 2

# \- Klinik hizmetleri için ilk model sınıfı (`Hizmet`) eklendi.

# \- `HizmetController` ve `VeterinerController` oluşturularak `Index`, `Detay` ve `Ara` action metotları yazıldı.

# \- Varsayılan route yapısına `{id:int?}` kısıtı eklendi ve `Program.cs` içerisine istek/yanıt durumunu konsola yazdıran loglama middleware'i tanımlandı.

# \- Dependency Injection (`AddScoped`) kullanılarak `IHizmetServisi` ve `HizmetServisi` katmanı projeye dahil edildi.

# 

# \### Hafta 3

# \- Controller metotlarındaki düz metin (`Content`) çıktıları güçlü tipli (`@model`) Razor görünümlerine (`.cshtml`) dönüştürüldü.

# \- Veteriner hekimler için `Veteriner` modeli ile `IVeterinerServisi` ve `VeterinerServisi` oluşturularak `AddScoped` ile kaydedildi.

# \- Tekrar eden hizmet kartları için `\_HizmetKart.cshtml` Partial View şablonu hazırlandı ve Ana Sayfa, Hizmet Listesi ve Arama sayfalarında ortak kullanıldı.

# \- Kendi verisini servis katmanından çeken `KlinikOzetViewComponent` yazılarak `\_Layout.cshtml` alt bilgi alanına (`<vc:klinik-ozet />`) eklendi.

# 

# \### Hafta 4

# \- Evcil hayvan kayıtları için `EvcilHayvan` modeli, `IEvcilHayvanServisi` / `EvcilHayvanServisi` ve `EvcilHayvanController` eklendi.

# \- Over-posting (mass assignment) güvenlik açığını önlemek amacıyla form işlemleri için ayrı ViewModel sınıfları (`HizmetEkleViewModel`, `VeterinerEkleViewModel`, `EvcilHayvanEkleViewModel`) oluşturuldu.

# \- Hizmet, Veteriner ve Evcil Hayvan modüllerine `\[HttpGet]` / `\[HttpPost]` form çiftleri, `ModelState.IsValid` kontrolü ve Post-Redirect-Get (PRG) deseni uygulandı.

# \- Yönlendirme (`RedirectToAction`) sonrasında kullanıcıya tek seferlik işlem bildirimi göstermek için `TempData` (ve `TempData.Peek`), sayfa içi yardımcı bilgiler için `ViewData` / `ViewBag` ve sorgu filtrelemesi için `\[FromQuery]` kullanıldı.

# 

# \### Hafta 5

# \- Hafta 4'te elle kurulan tüm HTML formları ve bağlantılar Tag Helper yapısına (`asp-controller`, `asp-action`, `asp-route-\*`, `asp-for`, `asp-items`) dönüştürüldü.

# \- ViewModel sınıflarına `\[Display]` ve `\[DataType]` öznitelikleri eklendi; doğrulama yer tutucuları (`asp-validation-for`, `asp-validation-summary`) formlara yerleştirildi.

# \- CSRF saldırılarına karşı tüm `POST` formlarında otomatik anti-forgery token üretimi sağlandı ve `\[HttpPost]` metotlarına `\[ValidateAntiForgeryToken]` eklendi.

# \- Evcil hayvanların aşı geçmişi ve gelecek doz takibi için `AsiKaydi` modülü (`SelectList` ile hayvan seçimi destekli) sisteme dahil edildi.

# \- Sayfa düzeyinde `<environment>` ve `<cache>` Tag Helper'ları kullanıldı; ayrıca `TagHelpers/` klasörü altında özel `<ucret>` ve `<klinik-eposta>` Tag Helper sınıfları yazıldı.

# 

# \### Hafta 6

# \- ViewModel sınıflarına `DataAnnotations` doğrulama kuralları (`\[Required]`, `\[StringLength]`, `\[Range]`, `\[EmailAddress]`, `\[Compare]`, `\[RegularExpression]`) ve Türkçe `ErrorMessage` mesajları eklendi; zorunlu değer tipleri (`int?`, `decimal?`, `DateTime?`) nullable yapılarak bağlama hataları önlendi.

# \- Özel doğrulama kuralları için `Validation/` klasöründe `BuyukHarfleBaslarAttribute` ve `GecmisTarihAttribute` sınıfları yazıldı; çoklu alan kontrolü için `IValidatableObject` (`AsiKaydiEkleViewModel` ve `HizmetEkleViewModel`) uygulandı.

# \- Controller `POST` metotlarında mükerrer kayıt kontrolleri `ModelState.AddModelError` ile `ModelState.IsValid` kontrolüne taşındı.

# \- Tüm form sayfalarında `\_ValidationScriptsPartial` ile istemci tarafı doğrulama (jQuery Validation + Unobtrusive) etkinleştirildi; Türkçe ondalık sayı uyumu için `Program.cs` içerisine `tr-TR` kültür ayarı (`UseRequestLocalization`) ve `wwwroot/js/dogrulama-tr.js` eklendi.

# 

# \### Hafta 7

# \- `Program.cs` içerisine `AddDistributedMemoryCache`, `AddSession` (`IdleTimeout = 20 dk`, `HttpOnly`, `SameSite = Lax`) ve `UseSession` middleware yapılandırması eklendi.

# \- İncelenen son klinik hizmetini hatırlamak (`SonIncelenenHizmet`) ve açık/koyu görünüm tercihini saklamak (`Tema`) için `CookieOptions` ile kalıcı Cookie yazma, `int.TryParse` ile güvenli okuma ve `Response.Cookies.Delete` ile silme işlemleri uygulandı.

# \- Session üzerinde nesne listesi saklayabilmek için `SessionUzantilari` (`NesneYaz<T>` ve `NesneOku<T>`) JSON serileştirme metotları yazıldı.

# \- Randevu modülü öncesinde geçici olarak seçilen işlemleri tutan Hizmet Planlama Sepeti (`SepetSatiri`, `SepetController`) ve `SepetRozetiViewComponent` denendi.

# \- Identity eklenene kadar geçici aktif rol bilgisi (`Uye` / `Veteriner`) sunucu tarafında `Session` üzerinde tutuldu (`OturumController`) ve hasta kayıt onaylama işleminde sunucu kontrolü yapıldı.

# 

# \### Hafta 8

# \- Klinik hizmetlerine `Kategori` alanı eklendi ve gruplama/sayfalama senaryolarını test edebilmek için örnek veri kümesi 11 hizmete çıkarıldı.

# \- Hizmet listeleme ekranına (`HizmetController.Index` ve `HizmetListeViewModel`) `IEnumerable<Hizmet>` üzerinden kategori/kelime süzme (`Where`), çok ölçütlü sıralama (`OrderBy`, `OrderByDescending`, `ThenBy`) ve sayfalama (`Count`, `Math.Clamp`, `Skip`, `Take`, `ToList`) eklendi.

# \- Hizmet detay sayfasının altına aynı kategorideki en uygun fiyatlı ilk 3 alternatif hizmeti getiren (`Where` + `OrderBy` + `Take(3)` + `ToList()`) benzer hizmetler bölümü eklendi.

# \- Toplama ve gruplama operatörlerini (`Count`, `Sum`, `Average`, `Min`, `Max`, `Any`, `All`, `GroupBy`, `Distinct`) hem method syntax hem query syntax ile kullanan Klinik İstatistikleri ekranı (`/Hizmet/Istatistik`) oluşturuldu.

# \- Türkçe karakter (`İ`/`i`, `I`/`ı`) aramalarında doğru sonuç almak için metin filtreleri `StringComparison.CurrentCultureIgnoreCase` olarak güncellendi.

# 

# \### Hafta 9

# \- Projeye `.NET 10` uyumlu `Microsoft.EntityFrameworkCore.Sqlite`, `Design` ve `Tools` (`10.0.15`) paketleri eklendi; `appsettings.json` içerisine SQLite bağlantı dizesi tanımlandı ve `Program.cs` üzerinde `AddDbContext<VetKlinikContext>` kaydı yapıldı.

# \- Entity sınıflarına şema öznitelikleri (`\[Key]`, `\[Required]`, `\[MaxLength]`, `\[NotMapped]`, `\[Index(..., IsUnique = true)]`) eklendi.

# \- Bellekteki statik listeler kaldırılarak `Data/VetKlinikContext.cs` içerisine `DbSet` tabloları (`Hizmetler`, `Veterinerler`, `EvcilHayvanlar`, `AsiKayitlari`) ve `OnModelCreating` / `HasData` başlangıç (seed) verileri taşındı; ilk Code First migration (`Ilk`) üretildi.

# \- `Hizmet`, `Veteriner`, `EvcilHayvan` ve `AsiKaydi` modüllerinin tamamında `ToList`, `Find`, `Add`, `Remove`, `SaveChanges` ve EF Core Change Tracking ile iki adımlı (`GET` onay + `POST` `\[ActionName("Sil")]`) CRUD işlemleri tamamlandı.

# 

# \### Hafta 10

# \- Hizmet kategorileri için `Kategori` entity sınıfı ve `Kategoriler` tablosu oluşturularak `Kategori` - `Hizmet` ve `EvcilHayvan` - `AsiKaydi` bire-çok ilişkileri (`Iliskiler` migration) kuruldu.

# \- İlişkili veriler `Include` ile yüklendi; liste, filtreleme, sıralama, sayfalama ve istatistik sorguları `IQueryable<T>` üzerinden veritabanına taşındı.

# \- Tüm servis, ViewComponent ve Controller metotları `async` / `await` yapısına geçirildi.

# 

# \## Proje Tamamlama Geliştirmeleri

# 

# \- Hafta 7'de geçici olarak kullanılan Session rol simülasyonu ve hizmet planlama sepeti kaldırılarak `ASP.NET Core Identity` entegre edildi; `Admin` (`b241200005@sakarya.edu.tr`), `Veteriner` ve `Uye` rolleri, giriş/kayıt sayfaları, `AdminController` yönetim paneli ve kayıt sahipliği (IDOR) kontrolleri eklendi.

# \- Üst menü ve açık/koyu tema görünümü Bootstrap 5.3 tema yapısına uygun olarak düzenlendi ve yetkisiz işlem butonları rol bazlı gizlendi.

# \- Hekimlerin verebildiği hizmetler için `VeterinerHizmet` çoka-çok tablosu ve `Randevu` modülü (`RandevuModulu` migration) oluşturuldu; hekim çalışma saatleri ile hizmet süresini (`SureDakika`) dikkate alan çakışma kontrolü, `"Bekliyor"` durumunda randevu oluşturma, onay/red akışı ve muayene notu girişi eklendi.

# \- DTO döndüren LINQ tabanlı `KlinikApiController` (`/api/klinik/...`) REST API uçları ve aynı servis katmanını kullanan Bearer anahtar korumalı `/mcp` sunucusu (`uygun\_saatler`, `asi\_takvimi`, `randevu\_olustur`) sisteme dahil edildi.

# 

# \---

# 

# \## Veritabanı Modeli (ER Diyagramı)

# 

# Veritabanında `Kategori` - `Hizmet`, `UygulamaKullanici` (`AspNetUsers`) - `EvcilHayvan`, `EvcilHayvan` - `AsiKaydi` ve `EvcilHayvan` / `Veteriner` / `Hizmet` - `Randevu` arasında bire-çok (1-N); `Veteriner` ile `Hizmet` arasında ise `VeterinerHizmet` ara tablosu üzerinden çoka-çok (N-N) ilişki bulunmaktadır.

# 

# ```mermaid

# erDiagram

# &#x20;   AspNetUsers ||--o{ EvcilHayvanlar : sahip

# &#x20;   Kategoriler ||--o{ Hizmetler : kategori

# &#x20;   Veterinerler ||--o{ VeterinerHizmetler : hekim

# &#x20;   Hizmetler ||--o{ VeterinerHizmetler : hizmet

# &#x20;   EvcilHayvanlar ||--o{ AsiKayitlari : asi

# &#x20;   EvcilHayvanlar ||--o{ Randevular : hasta

# &#x20;   Veterinerler ||--o{ Randevular : hekim

# &#x20;   Hizmetler ||--o{ Randevular : islem

# 

# &#x20;   AspNetUsers {

# &#x20;       string Id PK

# &#x20;       string Email

# &#x20;       string AdSoyad

# &#x20;       string McpAnahtari

# &#x20;   }

# &#x20;   Kategoriler {

# &#x20;       int Id PK

# &#x20;       string Ad

# &#x20;   }

# &#x20;   Hizmetler {

# &#x20;       int Id PK

# &#x20;       int KategoriId FK

# &#x20;       string Ad

# &#x20;       int SureDakika

# &#x20;       decimal Ucret

# &#x20;       bool AktifMi

# &#x20;   }

# &#x20;   Veterinerler {

# &#x20;       int Id PK

# &#x20;       string AdSoyad

# &#x20;       string Uzmanlik

# &#x20;       string Eposta

# &#x20;       string CalismaSaatleri

# &#x20;       bool BugunMusaitMi

# &#x20;   }

# &#x20;   VeterinerHizmetler {

# &#x20;       int VeterinerId PK

# &#x20;       int HizmetId PK

# &#x20;   }

# &#x20;   EvcilHayvanlar {

# &#x20;       int Id PK

# &#x20;       string SahipKullaniciId FK

# &#x20;       string Ad

# &#x20;       string Tur

# &#x20;       string Irk

# &#x20;       DateTime DogumTarihi

# &#x20;       decimal Kilo

# &#x20;       bool KlinikOnayliMi

# &#x20;   }

# &#x20;   AsiKayitlari {

# &#x20;       int Id PK

# &#x20;       int EvcilHayvanId FK

# &#x20;       string AsiAdi

# &#x20;       DateTime YapildigiTarih

# &#x20;       DateTime SonrakiDozTarihi

# &#x20;   }

# &#x20;   Randevular {

# &#x20;       int Id PK

# &#x20;       int EvcilHayvanId FK

# &#x20;       int VeterinerId FK

# &#x20;       int HizmetId FK

# &#x20;       DateTime RandevuTarihi

# &#x20;       int SureDakika

# &#x20;       decimal Ucret

# &#x20;       string Durum

# &#x20;       string MuayeneNotu

# &#x20;   }

# ```

# 

# \## Uygulama Ekran Görüntüleri

# 

# \### Ana Sayfa ve Hizmetler

# !\[Ana Sayfa](docs/anasayfa.png)

# 

# \### Randevu Oluşturma ve Uygun Saat Sorgulama

# !\[Randevu Oluşturma](docs/randevu-ekle.png)

# 

# \### Randevu Detayı ve Hekim Muayene Notu

# !\[Randevu Detayı](docs/randevu-detay.png)

# 

# \### Yönetim Paneli ve Hizmet Ciro Raporu

# !\[Yönetim Paneli](docs/admin-panel.png)

# 

# \## REST API Uçları ve Örnek İstek / Cevap

# 

# `KlinikApiController` (`/api/klinik`) üzerinde LINQ sorguları ile filtreleme ve raporlama yapılmış; Entity yerine DTO sınıfları (`VeterinerDto`, `UygunHekimSaatModel`, `HayvanAsiTakvimiDto`, `HizmetRaporDto`, `RandevuDto`) ve uygun HTTP durum kodları (`200`, `201`, `400`, `401`, `403`, `404`) kullanılmıştır.

# 

# | Metot | Uç (Endpoint) | Yetki | Açıklama |

# | :--- | :--- | :--- | :--- |

# | `GET` | `/api/klinik/veterinerler?uzmanlik=...` | Herkese Açık | Hekimleri ve verdikleri hizmetleri uzmanlık filtresiyle listeler |

# | `GET` | `/api/klinik/uygun-saatler?hizmetId=1\&tarih=2026-12-20` | Herkese Açık | Seçilen hizmetin süresine ve hekim mesaisine göre boş saatleri döndürür |

# | `GET` | `/api/klinik/evcil-hayvanlar/{id}/asilar` | Giriş Yapmış Üye / Personel | İlgili hayvanın geçmiş ve yaklaşan aşılarını getirir |

# | `GET` | `/api/klinik/hizmet-raporu` | `Admin`, `Veteriner` | Hizmet türüne göre randevu sayısı ve toplam ciro raporunu verir |

# | `POST` | `/api/klinik/randevular` | Giriş Yapmış Üye / `Admin` | Çakışma kontrolü yaparak `"Bekliyor"` durumunda randevu oluşturur |

# 

# \### Örnek İstek

# 

# ```http

# GET /api/klinik/uygun-saatler?hizmetId=1\&tarih=2026-12-20 HTTP/1.1

# Host: localhost:5142

# ```

# 

# \### Örnek Cevap (`200 OK`)

# 

# ```json

# \[

# &#x20; {

# &#x20;   "veterinerId": 1,

# &#x20;   "veterinerAdSoyad": "Dr. Ahmet Yılmaz",

# &#x20;   "uzmanlik": "Cerrahi ve Küçük Hayvan",

# &#x20;   "calismaSaatleri": "09:00 - 17:00",

# &#x20;   "bosSaatler": \["09:00", "09:30", "10:00", "10:30", "12:00", "12:30"]

# &#x20; },

# &#x20; {

# &#x20;   "veterinerId": 2,

# &#x20;   "veterinerAdSoyad": "Dr. Zeynep Kaya",

# &#x20;   "uzmanlik": "Dahiliye ve Aşılama",

# &#x20;   "calismaSaatleri": "09:30 - 18:00",

# &#x20;   "bosSaatler": \["09:30", "10:00", "10:30", "11:00"]

# &#x20; }

# ]

# ```

# 

# \## MCP Sunucusu ve Araçları

# 

# Uygulama `/mcp` adresinde `ModelContextProtocol.AspNetCore` paketiyle çalışan ve Bearer anahtar yetkilendirmesi ile korunan bir MCP sunucusu sunar. Giriş yapan kullanıcılar `/Hesap/Profil` ekranından kişisel erişim anahtarlarını alarak yalnızca kendi yetkileri dahilindeki verilere ulaşabilir.

# 

# \- \*\*`uygun\_saatler(hizmetId, tarih)`\*\*: Seçilen tarih ve hizmet için uygun hekimleri ve boş saatleri listeler.

# \- \*\*`asi\_takvimi(hayvanAdi)`\*\*: Oturum sahibi kullanıcıya ait evcil hayvanın geçmiş ve yaklaşan aşılarını getirir.

# \- \*\*`randevu\_olustur(hayvanAdi, hizmetId, veterinerId, tarihSaat, not)`\*\*: Hizmet süresi ve mesai saatlerini kontrol ederek `"Bekliyor"` durumunda yeni randevu oluşturur; çakışma varsa sebebini açıklar.

# 

# \### MCP Inspector Test Ekranı

# !\[MCP Inspector](docs/mcp-inspector.png)

