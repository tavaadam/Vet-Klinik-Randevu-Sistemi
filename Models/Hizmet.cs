using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetKlinikRandevuSistemi.Models;

public class Hizmet
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string Ad { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Kategori { get; set; } = "Muayene ve Teşhis";

    [Required, MaxLength(300)]
    public string Aciklama { get; set; } = string.Empty;

    public int SureDakika { get; set; }

    public decimal Ucret { get; set; }

    public bool AktifMi { get; set; } = true;

    // Veritabani tablosuna sutun olarak eklenmez; yalnizca arayuzde sepet durumunu gostermek icin kullanilir
    [NotMapped]
    public bool PlanlamadaSeciliMi { get; set; }
}
