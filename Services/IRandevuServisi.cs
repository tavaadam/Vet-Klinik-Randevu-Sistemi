using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.Dtos;

namespace VetKlinikRandevuSistemi.Services;

public interface IRandevuServisi
{
    IQueryable<Randevu> Sorgula();
    Task<List<Randevu>> HepsiniGetirAsync();
    Task<Randevu?> IdIleGetirAsync(int id);
    Task<List<UygunHekimSaatModel>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih);
    Task<List<HizmetRaporDto>> HizmetRaporuGetirAsync();
    Task<(bool Basarili, string Mesaj, Randevu? Kayit)> OlusturAsync(
        int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string? sikayetNotu);
    Task<(bool Basarili, string Mesaj)> GuncelleAsync(
        int id, int evcilHayvanId, int hizmetId, int veterinerId, DateTime baslangic, string? sikayetNotu);
    Task<bool> DurumGuncelleAsync(int id, string yeniDurum);
    Task<bool> MuayeneNotuKaydetAsync(int id, string muayeneNotu);
    Task<bool> SilAsync(int id);
}