using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IEvcilHayvanServisi
{
    IQueryable<EvcilHayvan> Sorgula();
    Task<List<EvcilHayvan>> HepsiniGetirAsync();
    Task<EvcilHayvan?> IdIleGetirAsync(int id);
    Task<int> ToplamSayiGetirAsync();
    Task EkleAsync(EvcilHayvan yeniHayvan);
    Task<bool> GuncelleAsync(int id, EvcilHayvanEkleViewModel girdi);
    Task<bool> SilAsync(int id);
    Task<bool> KlinikOnaylaAsync(int id);
}
