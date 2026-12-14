using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models;

public class AsiKaydi
{
    [Key]
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }

    public EvcilHayvan? EvcilHayvan { get; set; }

    [Required, MaxLength(80)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateTime YapildigiTarih { get; set; }

    public DateTime SonrakiDozTarihi { get; set; }

    [MaxLength(250)]
    public string? Notlar { get; set; }
}
