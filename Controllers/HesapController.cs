using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetKlinikRandevuSistemi.Models;
using VetKlinikRandevuSistemi.Models.ViewModels;

namespace VetKlinikRandevuSistemi.Controllers;

public class HesapController : Controller
{
    private readonly UserManager<UygulamaKullanici> _userManager;
    private readonly SignInManager<UygulamaKullanici> _signInManager;

    public HesapController(
        UserManager<UygulamaKullanici> userManager,
        SignInManager<UygulamaKullanici> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel girdi, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(girdi);

        var sonuc = await _signInManager.PasswordSignInAsync(
            girdi.Eposta.Trim(), girdi.Sifre, girdi.BeniHatirla, lockoutOnFailure: false);

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(girdi);
        }

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Kayit()
    {
        return View(new KayitViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel girdi)
    {
        if (!ModelState.IsValid)
            return View(girdi);

        var kullanici = new UygulamaKullanici
        {
            UserName = girdi.Eposta.Trim(),
            Email = girdi.Eposta.Trim(),
            AdSoyad = girdi.AdSoyad.Trim(),
            McpAnahtari = Guid.NewGuid().ToString("N")
        };

        var sonuc = await _userManager.CreateAsync(kullanici, girdi.Sifre);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError(string.Empty, hata.Description);
            return View(girdi);
        }

        await _userManager.AddToRoleAsync(kullanici, "Uye");
        await _signInManager.SignInAsync(kullanici, isPersistent: false);

        TempData["BasariMesaji"] = "Üyeliğiniz oluşturuldu, hoş geldiniz.";
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return RedirectToAction(nameof(Giris));

        if (string.IsNullOrWhiteSpace(kullanici.McpAnahtari))
        {
            kullanici.McpAnahtari = Guid.NewGuid().ToString("N");
            await _userManager.UpdateAsync(kullanici);
        }

        var roller = await _userManager.GetRolesAsync(kullanici);
        ViewBag.Roller = string.Join(", ", roller);
        return View(kullanici);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AnahtarYenile()
    {
        var kullanici = await _userManager.GetUserAsync(User);
        if (kullanici == null) return RedirectToAction(nameof(Giris));

        kullanici.McpAnahtari = Guid.NewGuid().ToString("N");
        await _userManager.UpdateAsync(kullanici);

        TempData["BasariMesaji"] = "Kişisel MCP / API erişim anahtarınız yenilendi.";
        return RedirectToAction(nameof(Profil));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Yetkisiz()
    {
        return View();
    }
}