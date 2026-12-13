using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models;

public class AsiKaydi
{
    [Key]
    public int Id { get; set; }

    // Iliskiler (Foreign Key + Navigation) gelecek hafta kurulacagi icin simdilik duz tam sayi sutunu
    public int EvcilHayvanId { get; set; }

    [Required, MaxLength(40)]
    public string EvcilHayvanAdi { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string AsiAdi { get; set; } = string.Empty;

    public DateTime YapildigiTarih { get; set; }

    public DateTime SonrakiDozTarihi { get; set; }

    [MaxLength(250)]
    public string? Notlar { get; set; }
}
