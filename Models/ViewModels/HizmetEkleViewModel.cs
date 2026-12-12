using System.ComponentModel.DataAnnotations;
using VetKlinikRandevuSistemi.Validation;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class HizmetEkleViewModel : IValidatableObject
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [BuyukHarfleBaslar]
    [Display(Name = "Hizmet Adı")]
    public string? Ad { get; set; }

    [Required(ErrorMessage = "Lütfen bir hizmet kategorisi seçiniz.")]
    [Display(Name = "Hizmet Kategorisi")]
    public string? Kategori { get; set; } = "Muayene ve Teşhis";

    [StringLength(300, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Hizmet Açıklaması")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(5, 300, ErrorMessage = "{0} {1} ile {2} dakika arasında olmalıdır.")]
    [Display(Name = "İşlem Süresi (Dakika)")]
    public int? SureDakika { get; set; } = 30;

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(50.0, 50000.0, ErrorMessage = "{0} {1} ile {2} TL arasında olmalıdır.")]
    [Display(Name = "Hizmet Ücreti (TL)")]
    public decimal? Ucret { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(Ad) &&
            !string.IsNullOrWhiteSpace(Aciklama) &&
            string.Equals(Ad.Trim(), Aciklama.Trim(), StringComparison.CurrentCultureIgnoreCase))
        {
            yield return new ValidationResult(
                "Hizmet adı ile açıklaması birebir aynı olamaz.",
                new[] { nameof(Ad), nameof(Aciklama) });
        }
    }
}
