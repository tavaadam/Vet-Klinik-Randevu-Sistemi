namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class KategoriSatiriViewModel
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public int HizmetSayisi { get; set; }
}

public class HizmetKategoriSatiriViewModel
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public string KategoriAdi { get; set; } = string.Empty;
    public decimal Ucret { get; set; }
}

public class SorguKarsilastirmaViewModel
{
    public bool DuzeltildiMi { get; set; }
    public int ToplamSqlSorguSayisi { get; set; }
    public List<HizmetKategoriSatiriViewModel> Satirlar { get; set; } = new();
}
