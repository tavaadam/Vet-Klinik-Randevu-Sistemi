namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class HizmetEkleViewModel
{
    public string Ad { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public int SureDakika { get; set; } = 30;
    public decimal Ucret { get; set; }
}
