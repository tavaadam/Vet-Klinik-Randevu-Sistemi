namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class VeterinerEkleViewModel
{
    public string AdSoyad { get; set; } = string.Empty;
    public string Uzmanlik { get; set; } = string.Empty;
    public string CalismaSaatleri { get; set; } = string.Empty;
    public int DeneyimYili { get; set; }
    // Varsayilan deger false birakildi ki isaretlenmeyen checkbox form govdesinde gelmediginde false kalsin
    public bool BugunMusaitMi { get; set; }
}
