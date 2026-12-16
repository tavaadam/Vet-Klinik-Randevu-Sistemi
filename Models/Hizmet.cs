using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Models;

public class Hizmet
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Ad { get; set; } = string.Empty;

    public int KategoriId { get; set; }

    public Kategori? Kategori { get; set; }

    [Required, MaxLength(300)]
    public string Aciklama { get; set; } = string.Empty;

    public int SureDakika { get; set; }

    public decimal Ucret { get; set; }

    public bool AktifMi { get; set; } = true;

    public List<VeterinerHizmet> VeterinerHizmetler { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
}