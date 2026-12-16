using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models;

public class EvcilHayvan
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Tur { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Irk { get; set; } = string.Empty;

    public DateTime DogumTarihi { get; set; }

    public decimal Kilo { get; set; }

    [Required, MaxLength(60)]
    public string SahipAdSoyad { get; set; } = string.Empty;

    [MaxLength(15)]
    public string? SahipTelefon { get; set; }

    public string? SahipKullaniciId { get; set; }

    public bool KlinikOnayliMi { get; set; }

    public List<AsiKaydi> AsiKayitlari { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}