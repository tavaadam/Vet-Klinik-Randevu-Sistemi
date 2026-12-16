using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Mcp;

[McpServerToolType]
public class KlinikMcpAraclari
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly IRandevuServisi _randevuServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;
    private readonly IAsiKaydiServisi _asiKaydiServisi;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KlinikMcpAraclari(
        IRandevuServisi randevuServisi,
        IEvcilHayvanServisi evcilHayvanServisi,
        IAsiKaydiServisi asiKaydiServisi,
        IHttpContextAccessor httpContextAccessor)
    {
        _randevuServisi = randevuServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
        _asiKaydiServisi = asiKaydiServisi;
        _httpContextAccessor = httpContextAccessor;
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Seçilen hizmet ID ve tarih (YYYY-AA-GG) için boş olan veteriner hekimleri ve saatleri listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Klinik hizmet ID numarası (örn: 1 Genel Muayene, 2 Karma Aşı)")] int hizmetId,
        [Description("Randevu tarihi (YYYY-AA-GG biçiminde, örn: 2026-12-20)")] string tarih)
    {
        if (!DateTime.TryParse(tarih, CultureInfo.InvariantCulture, DateTimeStyles.None, out var seciliTarih))
            return "Tarih formatı geçersiz. Lütfen YYYY-AA-GG (örn: 2026-12-20) biçiminde giriniz.";

        var uygunlar = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId, seciliTarih);
        if (uygunlar.Count == 0)
            return $"{seciliTarih:dd.MM.yyyy} tarihinde bu hizmet için uygun hekim veya boş saat bulunamadı.";

        return JsonSerializer.Serialize(uygunlar, JsonAyarlari);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Giriş yapan kullanıcıya ait evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.")]
    public async Task<string> AsiTakvimi(
        [Description("Evcil hayvanın adı (örn: Pamuk)")] string hayvanAdi)
    {
        var kullanici = _httpContextAccessor.HttpContext?.User;
        var kullaniciId = kullanici?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (kullanici == null || string.IsNullOrEmpty(kullaniciId))
            return "Yetkisiz erişim: Geçerli bir kullanıcı oturumu bulunamadı.";

        var personelMi = kullanici.IsInRole("Admin") || kullanici.IsInRole("Veteriner");
        var tumHayvanlar = await _evcilHayvanServisi.HepsiniGetirAsync();

        var hayvan = tumHayvanlar.FirstOrDefault(h =>
            (personelMi || h.SahipKullaniciId == kullaniciId) &&
            string.Equals(h.Ad, hayvanAdi.Trim(), StringComparison.CurrentCultureIgnoreCase));

        if (hayvan == null)
            return $"Hesabınıza kayıtlı '{hayvanAdi}' adında bir evcil hayvan bulunamadı.";

        var asilar = await _asiKaydiServisi.HayvanaGoreGetirAsync(hayvan.Id);
        var sonuc = new
        {
            EvcilHayvan = hayvan.Ad,
            hayvan.Tur,
            GecmisAsilar = asilar
                .Where(a => a.YapildigiTarih <= DateTime.Today)
                .Select(a => new
                {
                    a.AsiAdi,
                    YapildigiTarih = a.YapildigiTarih.ToString("dd.MM.yyyy"),
                    SonrakiDozTarihi = a.SonrakiDozTarihi.ToString("dd.MM.yyyy"),
                    a.Notlar
                }),
            YaklasanAsilar = asilar
                .Where(a => a.SonrakiDozTarihi >= DateTime.Today)
                .Select(a => new
                {
                    a.AsiAdi,
                    SonrakiDozTarihi = a.SonrakiDozTarihi.ToString("dd.MM.yyyy")
                })
        };

        return JsonSerializer.Serialize(sonuc, JsonAyarlari);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Kullanıcının evcil hayvanı için 'Bekliyor' durumunda randevu oluşturur; çakışma varsa nedenini açıklar.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvanın adı (örn: Pamuk)")] string hayvanAdi,
        [Description("Hizmet ID numarası (örn: 1)")] int hizmetId,
        [Description("Veteriner hekim ID numarası (örn: 1)")] int veterinerId,
        [Description("Randevu tarih ve saati (YYYY-AA-GG SS:DD, örn: 2026-12-20 15:00)")] string tarihSaat,
        [Description("İsteğe bağlı şikayet notu")] string? not = null)
    {
        var kullanici = _httpContextAccessor.HttpContext?.User;
        var kullaniciId = kullanici?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (kullanici == null || string.IsNullOrEmpty(kullaniciId))
            return "Yetkisiz erişim: Geçerli bir kullanıcı oturumu bulunamadı.";

        var adminMi = kullanici.IsInRole("Admin");
        var tumHayvanlar = await _evcilHayvanServisi.HepsiniGetirAsync();

        var hayvan = tumHayvanlar.FirstOrDefault(h =>
            (adminMi || h.SahipKullaniciId == kullaniciId) &&
            string.Equals(h.Ad, hayvanAdi.Trim(), StringComparison.CurrentCultureIgnoreCase));

        if (hayvan == null)
            return $"Hesabınıza ait '{hayvanAdi}' adında bir evcil hayvan bulunamadığı için randevu oluşturulamadı.";

        if (!DateTime.TryParse(tarihSaat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
            return "Tarih ve saat formatı geçersiz. Lütfen 'YYYY-AA-GG SS:DD' (örn: 2026-12-20 15:00) biçiminde giriniz.";

        var sonuc = await _randevuServisi.OlusturAsync(hayvan.Id, hizmetId, veterinerId, baslangic, not);
        if (!sonuc.Basarili || sonuc.Kayit == null)
            return $"Randevu oluşturulamadı: {sonuc.Mesaj}";

        return JsonSerializer.Serialize(new
        {
            sonuc.Mesaj,
            RandevuId = sonuc.Kayit.Id,
            EvcilHayvan = sonuc.Kayit.EvcilHayvan?.Ad,
            Hizmet = sonuc.Kayit.Hizmet?.Ad,
            Veteriner = sonuc.Kayit.Veteriner?.AdSoyad,
            TarihSaat = sonuc.Kayit.RandevuTarihi.ToString("dd.MM.yyyy HH:mm"),
            sonuc.Kayit.Durum
        }, JsonAyarlari);
    }
}