namespace VetKlinikRandevuSistemi.Models.ViewModels;

public class KategoriOzetViewModel
{
    public int KategoriId { get; set; }
    public string KategoriAdi { get; set; } = string.Empty;
    public int HizmetAdedi { get; set; }
    public decimal OrtalamaUcret { get; set; }
    public double OrtalamaSureDakika { get; set; }
}

public class TurOzetViewModel
{
    public string TurAdi { get; set; } = string.Empty;
    public int HastaSayisi { get; set; }
    public decimal OrtalamaKilo { get; set; }
}

public class KlinikIstatistikViewModel
{
    public int ToplamHizmetSayisi { get; set; }
    public int EkonomikHizmetSayisi { get; set; }
    public decimal ToplamListeUcreti { get; set; }
    public decimal OrtalamaHizmetUcreti { get; set; }
    public decimal EnDusukUcret { get; set; }
    public decimal EnYuksekUcret { get; set; }
    public bool YuksekUcretliIslemVarMi { get; set; }
    public bool TumHizmetlerAktifMi { get; set; }
    public int YaklasanAsiSayisi { get; set; }

    public List<KategoriOzetViewModel> KategoriOzetleri { get; set; } = new();
    public List<TurOzetViewModel> HayvanTurOzetleri { get; set; } = new();
    public List<string> UzmanlikAlanlari { get; set; } = new();
    public List<string> KayitliHayvanSahipleri { get; set; } = new();
}
