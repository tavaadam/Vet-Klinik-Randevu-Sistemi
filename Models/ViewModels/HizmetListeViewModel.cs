namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class HizmetListeViewModel
{
    public List<Hizmet> Hizmetler { get; set; } = new();
    public string? SeciliKategori { get; set; }
    public string? ArananKelime { get; set; }
    public string Sirala { get; set; } = "ad";
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyu { get; set; } = 4;
    public int ToplamHizmet { get; set; }
    public int ToplamSayfa { get; set; } = 1;
}
