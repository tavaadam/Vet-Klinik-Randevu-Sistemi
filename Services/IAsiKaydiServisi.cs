using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IAsiKaydiServisi
{
    IQueryable<AsiKaydi> Sorgula();
    Task<List<AsiKaydi>> HepsiniGetirAsync();
    Task<List<AsiKaydi>> HayvanaGoreGetirAsync(int evcilHayvanId);
    Task<AsiKaydi?> IdIleGetirAsync(int id);
    Task<int> ToplamSayiGetirAsync();
    Task EkleAsync(AsiKaydi yeniAsi);
    Task<bool> GuncelleAsync(int id, AsiKaydiEkleViewModel girdi);
    Task<bool> SilAsync(int id);
}
