using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.Dtos;
using VetKlinikRandevuSistemi.Services;

namespace VetKlinikRandevuSistemi.Controllers;

[ApiController]
[Route("api/klinik")]
public class KlinikApiController : ControllerBase
{
    private readonly IVeterinerServisi _veterinerServisi;
    private readonly IHizmetServisi _hizmetServisi;
    private readonly IEvcilHayvanServisi _evcilHayvanServisi;
    private readonly IAsiKaydiServisi _asiKaydiServisi;
    private readonly IRandevuServisi _randevuServisi;

    public KlinikApiController(
        IVeterinerServisi veterinerServisi,
        IHizmetServisi hizmetServisi,
        IEvcilHayvanServisi evcilHayvanServisi,
        IAsiKaydiServisi asiKaydiServisi,
        IRandevuServisi randevuServisi)
    {
        _veterinerServisi = veterinerServisi;
        _hizmetServisi = hizmetServisi;
        _evcilHayvanServisi = evcilHayvanServisi;
        _asiKaydiServisi = asiKaydiServisi;
        _randevuServisi = randevuServisi;
    }

    [HttpGet("veterinerler")]
    public async Task<ActionResult<List<VeterinerDto>>> VeterinerleriListele([FromQuery] string? uzmanlik)
    {
        var hekimler = await _veterinerServisi.HepsiniGetirAsync();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            hekimler = hekimler
                .Where(v => v.Uzmanlik.Contains(uzmanlik.Trim(), StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }

        var sonuc = hekimler.Select(v => new VeterinerDto
        {
            Id = v.Id,
            AdSoyad = v.AdSoyad,
            Uzmanlik = v.Uzmanlik,
            CalismaSaatleri = v.CalismaSaatleri,
            DeneyimYili = v.DeneyimYili,
            BugunMusaitMi = v.BugunMusaitMi,
            VerdigiHizmetler = v.VeterinerHizmetler
                .Where(vh => vh.Hizmet != null)
                .Select(vh => vh.Hizmet!.Ad)
                .OrderBy(ad => ad)
                .ToList()
        }).ToList();

        return Ok(sonuc);
    }

    [HttpGet("uygun-saatler")]
    public async Task<ActionResult<List<UygunHekimSaatModel>>> UygunSaatleriGetir(
        [FromQuery] int hizmetId,
        [FromQuery] DateTime? tarih)
    {
        if (hizmetId <= 0 || !tarih.HasValue)
            return BadRequest(new { mesaj = "Geçerli bir hizmetId ve tarih parametresi gönderilmelidir." });

        var hizmet = await _hizmetServisi.IdIleGetirAsync(hizmetId);
        if (hizmet == null)
            return NotFound(new { mesaj = "Seçilen hizmet sistemde bulunamadı." });

        var uygunListe = await _randevuServisi.UygunSaatleriGetirAsync(hizmetId, tarih.Value);
        return Ok(uygunListe);
    }

    [Authorize]
    [HttpGet("evcil-hayvanlar/{id:int}/asilar")]
    public async Task<ActionResult<HayvanAsiTakvimiDto>> EvcilHayvanAsilari(int id)
    {
        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(id);
        if (hayvan == null)
            return NotFound(new { mesaj = "Evcil hayvan kaydı bulunamadı." });

        var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var personelMi = User.IsInRole("Admin") || User.IsInRole("Veteriner");
        if (!personelMi && hayvan.SahipKullaniciId != kullaniciId)
            return Forbid();

        var asilar = await _asiKaydiServisi.Sorgula()
            .Where(a => a.EvcilHayvanId == id)
            .OrderBy(a => a.SonrakiDozTarihi)
            .Select(a => new AsiKaydiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih.ToString("yyyy-MM-dd"),
                SonrakiDozTarihi = a.SonrakiDozTarihi.ToString("yyyy-MM-dd"),
                YaklasiyorMu = a.SonrakiDozTarihi >= DateTime.Today && a.SonrakiDozTarihi <= DateTime.Today.AddDays(60),
                Notlar = a.Notlar
            })
            .ToListAsync();

        return Ok(new HayvanAsiTakvimiDto
        {
            EvcilHayvanId = hayvan.Id,
            EvcilHayvanAdi = hayvan.Ad,
            Tur = hayvan.Tur,
            TumAsilar = asilar,
            YaklasanAsilar = asilar.Where(a => a.YaklasiyorMu).ToList()
        });
    }

    [Authorize(Roles = "Admin,Veteriner")]
    [HttpGet("hizmet-raporu")]
    public async Task<ActionResult<List<HizmetRaporDto>>> HizmetCiroRaporu()
    {
        var rapor = await _randevuServisi.HizmetRaporuGetirAsync();
        return Ok(rapor);
    }

    [Authorize]
    [HttpPost("randevular")]
    public async Task<ActionResult<RandevuDto>> RandevuOlustur([FromBody] RandevuOlusturDto istek)
    {
        var hayvan = await _evcilHayvanServisi.IdIleGetirAsync(istek.EvcilHayvanId);
        if (hayvan == null)
            return NotFound(new { mesaj = "Evcil hayvan kaydı bulunamadı." });

        var kullaniciId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!User.IsInRole("Admin") && hayvan.SahipKullaniciId != kullaniciId)
            return Forbid();

        var sonuc = await _randevuServisi.OlusturAsync(
            istek.EvcilHayvanId,
            istek.HizmetId,
            istek.VeterinerId,
            istek.RandevuTarihi,
            istek.SikayetNotu);

        if (!sonuc.Basarili || sonuc.Kayit == null)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        var dto = new RandevuDto
        {
            Id = sonuc.Kayit.Id,
            EvcilHayvanAdi = sonuc.Kayit.EvcilHayvan?.Ad ?? "-",
            HizmetAdi = sonuc.Kayit.Hizmet?.Ad ?? "-",
            VeterinerAdSoyad = sonuc.Kayit.Veteriner?.AdSoyad ?? "-",
            RandevuTarihi = sonuc.Kayit.RandevuTarihi.ToString("yyyy-MM-dd HH:mm"),
            SureDakika = sonuc.Kayit.SureDakika,
            Ucret = sonuc.Kayit.Ucret,
            Durum = sonuc.Kayit.Durum
        };

        return Created($"/api/klinik/randevular/{dto.Id}", dto);
    }
}