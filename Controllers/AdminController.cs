using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetKlinikRandevuSistemi.Data;
using VetKlinikRandevuSistemi.Models;

namespace VetKlinikRandevuSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly VetKlinikContext _db;
    private readonly UserManager<UygulamaKullanici> _userManager;

    public AdminController(VetKlinikContext db, UserManager<UygulamaKullanici> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewBag.HizmetSayisi = await _db.Hizmetler.CountAsync();
        ViewBag.VeterinerSayisi = await _db.Veterinerler.CountAsync();
        ViewBag.HayvanSayisi = await _db.EvcilHayvanlar.CountAsync();
        ViewBag.BekleyenHayvanlar = await _db.EvcilHayvanlar
            .Where(h => !h.KlinikOnayliMi)
            .OrderBy(h => h.Ad)
            .ToListAsync();

        var kullanicilar = await _userManager.Users.OrderBy(u => u.AdSoyad).ToListAsync();
        var liste = new List<(string AdSoyad, string Eposta, string Roller)>();
        foreach (var k in kullanicilar)
        {
            var roller = await _userManager.GetRolesAsync(k);
            liste.Add((k.AdSoyad, k.Email ?? "", string.Join(", ", roller)));
        }

        return View(liste);
    }
}