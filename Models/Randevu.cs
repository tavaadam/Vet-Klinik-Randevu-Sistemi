using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetKlinikRandevuSistemi.Models;

public static class RandevuDurumu
{
    public const string Bekliyor = "Bekliyor";
    public const string Onaylandi = "Onaylandı";
    public const string Reddedildi = "Reddedildi";
    public const string Tamamlandi = "Tamamlandı";
}

public class Randevu
{
    [Key]
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public DateTime RandevuTarihi { get; set; }

    public int SureDakika { get; set; }

    public decimal Ucret { get; set; }

    [Required, MaxLength(20)]
    public string Durum { get; set; } = RandevuDurumu.Bekliyor;

    [MaxLength(250)]
    public string? SikayetNotu { get; set; }

    [MaxLength(500)]
    public string? MuayeneNotu { get; set; }

    [NotMapped]
    public DateTime BitisTarihi => RandevuTarihi.AddMinutes(SureDakika);
}

public class UygunHekimSaatModel
{
    public int VeterinerId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public string CalismaSaatleri { get; set; } = string.Empty;
    public List<string> BosSaatler { get; set; } = new();
}