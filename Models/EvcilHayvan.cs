namespace VetKlinikRandevuSistemi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public DateTime DogumTarihi { get; set; }
    public decimal Kilo { get; set; }
    public string SahipAdSoyad { get; set; } = string.Empty;
    public string? SahipTelefon { get; set; }
    // Yalnizca klinik/hekim onayladiginda true olur (formdan dogrudan degistirilemez)
    public bool KlinikOnayliMi { get; set; }
}
