using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Services;

public interface IHizmetServisi
{
    IQueryable<Hizmet> Sorgula();
    Task<List<Hizmet>> HepsiniGetirAsync();
    Task<List<Hizmet>> OneCikanlariGetirAsync(int adet);
    Task<List<Kategori>> KategorileriGetirAsync();
    Task<List<KategoriSatiriViewModel>> KategoriOzetiGetirAsync();
    Task<Hizmet?> IdIleGetirAsync(int id);
    Task<int> ToplamSayiGetirAsync();
    Task<KlinikIstatistikViewModel> IstatistikGetirAsync();
    Task<SorguKarsilastirmaViewModel> SorguKarsilastirAsync(bool duzelt);
    Task EkleAsync(Hizmet yeniHizmet);
    Task<bool> GuncelleAsync(int id, HizmetEkleViewModel girdi);
    Task<bool> SilAsync(int id);
}
