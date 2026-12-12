namespace VetKlinikRandevuSistemi.Models;

public class Hizmet
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Kategori { get; set; } = "Muayene ve Teşhis";
    public string Aciklama { get; set; } = string.Empty;
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    // Sadece sunucu tarafinda yonetilir (over-posting korumasi icin ViewModel'de yer almaz)
    public bool AktifMi { get; set; } = true;
}
