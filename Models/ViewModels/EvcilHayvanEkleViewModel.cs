using System.ComponentModel.DataAnnotations;
using VetKlinikRandevuSistemi.Validation;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class EvcilHayvanEkleViewModel
{
    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [BuyukHarfleBaslar]
    [Display(Name = "Evcil Hayvan Adı")]
    public string? Ad { get; set; }

    [Required(ErrorMessage = "Lütfen hayvan türünü seçiniz.")]
    [Display(Name = "Türü")]
    public string? Tur { get; set; } = "Kedi";

    [StringLength(50, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [Display(Name = "Irkı")]
    public string? Irk { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [DataType(DataType.Date)]
    [GecmisTarih]
    [Display(Name = "Doğum Tarihi")]
    public DateTime? DogumTarihi { get; set; } = DateTime.Today.AddYears(-1);

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [Range(0.1, 150.0, ErrorMessage = "{0} {1} ile {2} kg arasında olmalıdır.")]
    [Display(Name = "Kilosu (kg)")]
    public decimal? Kilo { get; set; }

    [Required(ErrorMessage = "{0} boş bırakılamaz.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "{0} {2} ile {1} karakter arasında olmalıdır.")]
    [BuyukHarfleBaslar]
    [Display(Name = "Hayvan Sahibi Adı Soyadı")]
    public string? SahipAdSoyad { get; set; }

    // Zorunlu olmayan alan: bos birakilabilir, ancak doldurulursa cep telefonu kalibina uymalidir
    [RegularExpression(@"^05\d{9}$", ErrorMessage = "Cep telefonu 05XXXXXXXXX biçiminde (11 haneli) olmalıdır.")]
    [Display(Name = "Sahip Cep Telefonu (İsteğe Bağlı)")]
    public string? SahipTelefon { get; set; }
}
