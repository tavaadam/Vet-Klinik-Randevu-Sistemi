namespace VetKlinikRandevuSistemi.Models;

public class SepetSatiri
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal BirimUcret { get; set; }
    public int Adet { get; set; }
}
