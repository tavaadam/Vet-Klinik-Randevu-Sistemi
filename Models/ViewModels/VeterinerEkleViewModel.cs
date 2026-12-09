using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class VeterinerEkleViewModel
{
    [Display(Name = "Hekim Adı Soyadı")]
    public string AdSoyad { get; set; } = string.Empty;

    [Display(Name = "Uzmanlık Alanı")]
    public string Uzmanlik { get; set; } = string.Empty;

    [Display(Name = "Çalışma Saatleri")]
    public string CalismaSaatleri { get; set; } = string.Empty;

    [Display(Name = "Deneyim (Yıl)")]
    public int DeneyimYili { get; set; }

    [Display(Name = "Bugün randevu kabulüne müsait")]
    public bool BugunMusaitMi { get; set; }
}
