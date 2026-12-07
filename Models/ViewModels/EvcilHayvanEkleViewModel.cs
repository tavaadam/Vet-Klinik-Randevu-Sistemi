namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class EvcilHayvanEkleViewModel
{
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = "Kedi";
    public string Irk { get; set; } = string.Empty;
    public DateTime DogumTarihi { get; set; } = DateTime.Today.AddYears(-1);
    public decimal Kilo { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    // KlinikOnayliMi alani over-posting saldirisini engellemek icin burada bilerek yer almaz
}
