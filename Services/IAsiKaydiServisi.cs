using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Services;

public interface IAsiKaydiServisi
{
    List<AsiKaydi> HepsiniGetir();
    List<AsiKaydi> HayvanaGoreGetir(int evcilHayvanId);
    void Ekle(AsiKaydi yeniAsi);
}
