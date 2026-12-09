using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class EvcilHayvanEkleViewModel
{
    [Display(Name = "Evcil Hayvan Adı")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Türü")]
    public string Tur { get; set; } = "Kedi";

    [Display(Name = "Irkı")]
    public string Irk { get; set; } = string.Empty;

    [Display(Name = "Doğum Tarihi")]
    [DataType(DataType.Date)]
    public DateTime DogumTarihi { get; set; } = DateTime.Today.AddYears(-1);

    [Display(Name = "Kilosu (kg)")]
    public decimal Kilo { get; set; }

    [Display(Name = "Hayvan Sahibi Adı Soyadı")]
    public string SahipAdSoyad { get; set; } = string.Empty;
}
