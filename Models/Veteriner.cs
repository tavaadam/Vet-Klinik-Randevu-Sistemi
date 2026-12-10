namespace VetKlinikRandevuSistemi.Models;

public class Veteriner
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public string Eposta { get; set; } = string.Empty;
    public string CalismaSaatleri { get; set; } = string.Empty;
    public int DeneyimYili { get; set; }
    public bool BugunMusaitMi { get; set; } = true;
}
