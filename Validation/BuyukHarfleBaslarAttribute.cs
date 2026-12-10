using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Validation;

public class BuyukHarfleBaslarAttribute : ValidationAttribute
{
    public BuyukHarfleBaslarAttribute()
        : base("{0} büyük harfle başlamalıdır.")
    {
    }

    public override bool IsValid(object? value)
    {
        // Bosluk denetimi [Required] tarafindan yapilir
        if (value is not string metin || string.IsNullOrWhiteSpace(metin))
        {
            return true;
        }

        var temiz = metin.Trim();
        return char.IsUpper(temiz[0]);
    }
}
