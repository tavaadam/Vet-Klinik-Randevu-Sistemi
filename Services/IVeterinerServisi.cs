using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IVeterinerServisi
{
    List<Veteriner> HepsiniGetir();
    Veteriner? IdIleGetir(int id);
    void Ekle(Veteriner yeniVeteriner);
    bool Guncelle(int id, VeterinerEkleViewModel girdi);
    bool Sil(int id);
}
