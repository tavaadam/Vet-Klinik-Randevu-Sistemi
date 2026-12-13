using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IHizmetServisi
{
    List<Hizmet> HepsiniGetir();
    List<string> KategorileriGetir();
    Hizmet? IdIleGetir(int id);
    void Ekle(Hizmet yeniHizmet);
    bool Guncelle(int id, HizmetEkleViewModel girdi);
    bool Sil(int id);
}
