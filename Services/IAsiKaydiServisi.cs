using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IAsiKaydiServisi
{
    List<AsiKaydi> HepsiniGetir();
    List<AsiKaydi> HayvanaGoreGetir(int evcilHayvanId);
    AsiKaydi? IdIleGetir(int id);
    void Ekle(AsiKaydi yeniAsi);
    bool Guncelle(int id, AsiKaydiEkleViewModel girdi, EvcilHayvan hayvan);
    bool Sil(int id);
}
