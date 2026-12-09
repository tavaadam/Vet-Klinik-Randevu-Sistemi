using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class HizmetEkleViewModel
{
    [Display(Name = "Hizmet Adı")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Hizmet Açıklaması")]
    [DataType(DataType.MultilineText)]
    public string? Aciklama { get; set; }

    [Display(Name = "İşlem Süresi (Dakika)")]
    public int SureDakika { get; set; } = 30;

    [Display(Name = "Hizmet Ücreti (TL)")]
    public decimal Ucret { get; set; }
}
