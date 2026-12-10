using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class VeterinerServisi : IVeterinerServisi
{
    private static readonly List<Veteriner> _veterinerler = new()
    {
        new Veteriner
        {
            Id = 1,
            AdSoyad = "Dr. Ahmet Yılmaz",
            Uzmanlik = "Cerrahi ve Küçük Hayvan",
            Eposta = "ahmet.yilmaz@pativeteriner.com",
            CalismaSaatleri = "09:00 - 17:00",
            DeneyimYili = 9,
            BugunMusaitMi = true
        },
        new Veteriner
        {
            Id = 2,
            AdSoyad = "Dr. Zeynep Kaya",
            Uzmanlik = "Dahiliye ve Aşılama",
            Eposta = "zeynep.kaya@pativeteriner.com",
            CalismaSaatleri = "09:30 - 18:00",
            DeneyimYili = 6,
            BugunMusaitMi = true
        },
        new Veteriner
        {
            Id = 3,
            AdSoyad = "Dr. Murat Demir",
            Uzmanlik = "Dermatoloji ve Egzotik Hayvan",
            Eposta = "murat.demir@pativeteriner.com",
            CalismaSaatleri = "10:00 - 18:30",
            DeneyimYili = 5,
            BugunMusaitMi = false
        }
    };

    public List<Veteriner> HepsiniGetir()
    {
        return _veterinerler;
    }

    public Veteriner? IdIleGetir(int id)
    {
        return _veterinerler.FirstOrDefault(v => v.Id == id);
    }

    public void Ekle(Veteriner yeniVeteriner)
    {
        var yeniId = _veterinerler.Count > 0 ? _veterinerler.Max(v => v.Id) + 1 : 1;
        yeniVeteriner.Id = yeniId;
        _veterinerler.Add(yeniVeteriner);
    }
}
