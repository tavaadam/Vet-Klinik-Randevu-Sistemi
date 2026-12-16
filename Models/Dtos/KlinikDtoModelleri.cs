using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.Dtos;

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public string CalismaSaatleri { get; set; } = string.Empty;
    public int DeneyimYili { get; set; }
    public bool BugunMusaitMi { get; set; }
    public List<string> VerdigiHizmetler { get; set; } = new();
}

public class AsiKaydiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public string YapildigiTarih { get; set; } = string.Empty;
    public string SonrakiDozTarihi { get; set; } = string.Empty;
    public bool YaklasiyorMu { get; set; }
    public string? Notlar { get; set; }
}

public class HayvanAsiTakvimiDto
{
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public List<AsiKaydiDto> TumAsilar { get; set; } = new();
    public List<AsiKaydiDto> YaklasanAsilar { get; set; } = new();
}

public class HizmetRaporDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public string KategoriAdi { get; set; } = string.Empty;
    public int ToplamRandevuSayisi { get; set; }
    public int OnaylananRandevuSayisi { get; set; }
    public decimal ToplamCiro { get; set; }
}

public class RandevuOlusturDto
{
    [Required]
    public int EvcilHayvanId { get; set; }

    [Required]
    public int HizmetId { get; set; }

    [Required]
    public int VeterinerId { get; set; }

    [Required]
    public DateTime RandevuTarihi { get; set; }

    [MaxLength(250)]
    public string? SikayetNotu { get; set; }
}

public class RandevuDto
{
    public int Id { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string RandevuTarihi { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = string.Empty;
}