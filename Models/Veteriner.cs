using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VetKlinikRandevuSistemi.Models;

[Index(nameof(Eposta), IsUnique = true)]
public class Veteriner
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string AdSoyad { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Uzmanlik { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Eposta { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string CalismaSaatleri { get; set; } = string.Empty;

    public int DeneyimYili { get; set; }

    public bool BugunMusaitMi { get; set; } = true;

    public List<VeterinerHizmet> VeterinerHizmetler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}