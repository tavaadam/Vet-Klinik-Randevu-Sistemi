using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models;

public class Kategori
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Ad { get; set; } = string.Empty;

    public List<Hizmet> Hizmetler { get; set; } = new();
}
