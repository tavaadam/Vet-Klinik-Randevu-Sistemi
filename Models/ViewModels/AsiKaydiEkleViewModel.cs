using System.ComponentModel.DataAnnotations;
using VetKlinikRandevuSistemi.Validation;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class AsiKaydiEkleViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(80, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [BuyukHarfleBaslar]
    [Display(Name = "Aşı Adı")]
    public string? AsiAdi { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [GecmisTarih]
    [Display(Name = "Yapıldığı Tarih")]
    public DateTime? YapildigiTarih { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Bir Sonraki Doz Tarihi")]
    public DateTime? SonrakiDozTarihi { get; set; } = DateTime.Today.AddMonths(12);

    [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Hekim / Aşı Notu")]
    public string? Notlar { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (YapildigiTarih.HasValue &&
            SonrakiDozTarihi.HasValue &&
            SonrakiDozTarihi.Value.Date <= YapildigiTarih.Value.Date)
        {
            yield return new ValidationResult(
                "Bir sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.",
                new[] { nameof(SonrakiDozTarihi) });
        }
    }
}
