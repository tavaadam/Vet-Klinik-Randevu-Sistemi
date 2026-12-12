using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public interface IHizmetServisi
{
    List<Hizmet> HepsiniGetir();
    List<string> KategorileriGetir();
    Hizmet? IdIleGetir(int id);
    void Ekle(Hizmet yeniHizmet);
}
