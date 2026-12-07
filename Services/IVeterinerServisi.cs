using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public interface IVeterinerServisi
{
    List<Veteriner> HepsiniGetir();
    Veteriner? IdIleGetir(int id);
    void Ekle(Veteriner yeniVeteriner);
}
