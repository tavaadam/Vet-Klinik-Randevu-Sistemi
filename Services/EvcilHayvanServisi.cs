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
        },
        new EvcilHayvan
        {
            Id = 4,
            Ad = "Duman",
            Tur = "Kedi",
            Irk = "British Shorthair",
            DogumTarihi = new DateTime(2022, 11, 5),
            Kilo = 5.4m,
            SahipAdSoyad = "Ayşe Demir",
            SahipTelefon = "05321234567",
            KlinikOnayliMi = true
        },
        new EvcilHayvan
        {
            Id = 5,
            Ad = "Tarçın",
            Tur = "Köpek",
            Irk = "Cocker",
            DogumTarihi = new DateTime(2023, 1, 25),
            Kilo = 13.8m,
            SahipAdSoyad = "Caner Aydın",
            SahipTelefon = "05551112233",
            KlinikOnayliMi = true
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
        var yeniId = _hayvanlar.Any() ? _hayvanlar.Max(h => h.Id) + 1 : 1;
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
