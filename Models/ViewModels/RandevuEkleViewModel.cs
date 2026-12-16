using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class RandevuEkleViewModel
{
    [Required(ErrorMessage = "Lütfen bir evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Lütfen bir klinik hizmeti seçiniz.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Lütfen bir veteriner hekim seçiniz.")]
    [Display(Name = "Veteriner Hekim")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Lütfen randevu tarihini seçiniz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Randevu Tarihi")]
    public DateTime? Tarih { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Lütfen randevu saatini seçiniz.")]
    [RegularExpression(@"^\d{2}:\d{2}$", ErrorMessage = "Saat 09:30 biçiminde olmalıdır.")]
    [Display(Name = "Randevu Saati")]
    public string? Saat { get; set; } = "10:00";

    [StringLength(250, ErrorMessage = "{0} en fazla {1} karakter olabilir.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Şikayet / Randevu Notu (İsteğe Bağlı)")]
    public string? SikayetNotu { get; set; }
}