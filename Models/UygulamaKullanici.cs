using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VetKlinikRandevuSistemi.Models;

public class UygulamaKullanici : IdentityUser
{
    [Required, MaxLength(60)]
    public string AdSoyad { get; set; } = string.Empty;

    [MaxLength(64)]
    public string? McpAnahtari { get; set; }
}