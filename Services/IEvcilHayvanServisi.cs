using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IEvcilHayvanServisi
{
    List<EvcilHayvan> HepsiniGetir();
    EvcilHayvan? IdIleGetir(int id);
    void Ekle(EvcilHayvan yeniHayvan);
    bool Guncelle(int id, EvcilHayvanEkleViewModel girdi);
    bool Sil(int id);
    bool KlinikOnayla(int id);
}
