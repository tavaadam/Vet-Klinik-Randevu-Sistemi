using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public interface IEvcilHayvanServisi
{
    List<EvcilHayvan> HepsiniGetir();
    EvcilHayvan? IdIleGetir(int id);
    void Ekle(EvcilHayvan yeniHayvan);
    bool KlinikOnayla(int id);
}
