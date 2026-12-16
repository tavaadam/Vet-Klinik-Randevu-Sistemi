using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IVeterinerServisi
{
    IQueryable<Veteriner> Sorgula();
    Task<List<Veteriner>> HepsiniGetirAsync();
    Task<Veteriner?> IdIleGetirAsync(int id);
    Task<int> ToplamSayiGetirAsync();
    Task EkleAsync(Veteriner yeniVeteriner);
    Task<bool> GuncelleAsync(int id, VeterinerEkleViewModel girdi);
    Task HizmetleriGuncelleAsync(int veterinerId, List<int>? hizmetIdleri);
    Task<bool> SilAsync(int id);
}
