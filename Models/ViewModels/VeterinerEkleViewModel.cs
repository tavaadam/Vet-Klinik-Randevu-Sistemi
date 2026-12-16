using System.ComponentModel.DataAnnotations;
using VetKlinikRandevuSistemi.Validation;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class VeterinerEkleViewModel
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, MinimumLength = 5, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [BuyukHarfleBaslar]
    [Display(Name = "Hekim Adı Soyadı")]
    public string? AdSoyad { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [Display(Name = "Uzmanlık Alanı")]
    public string? Uzmanlik { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir kurumsal e-posta adresi giriniz.")]
    [Display(Name = "Kurumsal E-posta")]
    public string? Eposta { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Compare(nameof(Eposta), ErrorMessage = "Girilen e-posta adresleri birbiriyle aynı değil.")]
    [Display(Name = "Kurumsal E-posta (Tekrar)")]
    public string? EpostaTekrar { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [RegularExpression(@"^\d{2}:\d{2}\s*-\s*\d{2}:\d{2}$", ErrorMessage = "{0} 09:00 - 17:30 biçiminde olmalıdır.")]
    [Display(Name = "Çalışma Saatleri")]
    public string? CalismaSaatleri { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(0, 50, ErrorMessage = "{0} {1} ile {2} yıl arasında olmalıdır.")]
    [Display(Name = "Deneyim (Yıl)")]
    public int? DeneyimYili { get; set; }

    [Display(Name = "Bugün randevu kabulüne müsait")]
    public bool BugunMusaitMi { get; set; }

    [Display(Name = "Verebildiği Hizmetler")]
public List<int> SeciliHizmetIdleri { get; set; } = new();
}
