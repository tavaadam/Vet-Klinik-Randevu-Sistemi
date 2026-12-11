using System.Text.Json;

namespace VetKlinikRandevuSistemi.Services;

public static class SessionUzantilari
{
    public static void NesneYaz<T>(this ISession session, string anahtar, T deger)
    {
        session.SetString(anahtar, JsonSerializer.Serialize(deger));
    }

    public static T? NesneOku<T>(this ISession session, string anahtar)
    {
        var json = session.GetString(anahtar);
        return json is null ? default : JsonSerializer.Deserialize<T>(json);
    }
}
