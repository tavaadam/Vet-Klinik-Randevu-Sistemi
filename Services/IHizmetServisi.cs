using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public interface IHizmetServisi
{
    List<Hizmet> HepsiniGetir();
    Hizmet? IdIleGetir(int id);
    void Ekle(Hizmet yeniHizmet);
}
