using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public class EvcilHayvanServisi : IEvcilHayvanServisi
{
    private static readonly List<EvcilHayvan> _hayvanlar = new()
    {
        new EvcilHayvan
        {
            Id = 1,
            Ad = "Pamuk",
            Tur = "Kedi",
            Irk = "Tekir",
            DogumTarihi = new DateTime(2023, 4, 15),
            Kilo = 4.2m,
            SahipAdSoyad = "Ayşe Demir",
            SahipTelefon = "05321234567",
            KlinikOnayliMi = true
        },
        new EvcilHayvan
        {
            Id = 2,
            Ad = "Karabaş",
            Tur = "Köpek",
            Irk = "Golden Retriever",
            DogumTarihi = new DateTime(2021, 9, 10),
            Kilo = 28.5m,
            SahipAdSoyad = "Mehmet Çelik",
            SahipTelefon = "05439876543",
            KlinikOnayliMi = true
        },
        new EvcilHayvan
        {
            Id = 3,
            Ad = "Limon",
            Tur = "Kuş",
            Irk = "Muhabbet Kuşu",
            DogumTarihi = new DateTime(2024, 2, 20),
            Kilo = 0.1m,
            SahipAdSoyad = "Elif Şahin",
            SahipTelefon = null,
            KlinikOnayliMi = false
        }
    };

    public List<EvcilHayvan> HepsiniGetir()
    {
        return _hayvanlar;
    }

    public EvcilHayvan? IdIleGetir(int id)
    {
        return _hayvanlar.FirstOrDefault(h => h.Id == id);
    }

    public void Ekle(EvcilHayvan yeniHayvan)
    {
        var yeniId = _hayvanlar.Count > 0 ? _hayvanlar.Max(h => h.Id) + 1 : 1;
        yeniHayvan.Id = yeniId;
        _hayvanlar.Add(yeniHayvan);
    }

    public bool KlinikOnayla(int id)
    {
        var hayvan = IdIleGetir(id);
        if (hayvan == null)
        {
            return false;
        }

        hayvan.KlinikOnayliMi = true;
        return true;
    }
}
