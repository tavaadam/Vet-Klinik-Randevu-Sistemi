using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class AsiKaydiEkleViewModel
{
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Display(Name = "Yapıldığı Tarih")]
    [DataType(DataType.Date)]
    public DateTime YapildigiTarih { get; set; } = DateTime.Today;

    [Display(Name = "Bir Sonraki Doz Tarihi")]
    [DataType(DataType.Date)]
    public DateTime SonrakiDozTarihi { get; set; } = DateTime.Today.AddMonths(12);

    [Display(Name = "Hekim / Aşı Notu")]
    [DataType(DataType.MultilineText)]
    public string? Notlar { get; set; }
}
