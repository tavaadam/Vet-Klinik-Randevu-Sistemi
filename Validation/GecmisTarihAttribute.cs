using System.ComponentModel.DataAnnotations;

namespace VetKlinikRandevuSistemi.Validation;

public class GecmisTarihAttribute : ValidationAttribute
{
    public GecmisTarihAttribute()
        : base("{0} bugünden ileri bir tarih olamaz.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is DateTime tarih)
        {
            return tarih.Date <= DateTime.Today;
        }

        return true;
    }
}
