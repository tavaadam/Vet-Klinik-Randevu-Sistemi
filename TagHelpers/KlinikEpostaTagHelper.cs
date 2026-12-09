using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinikRandevuSistemi.TagHelpers;

// Kullanim: <klinik-eposta hesap="iletisim" />
public class KlinikEpostaTagHelper : TagHelper
{
    private const string AlanAdi = "pativeteriner.com";

    public string Hesap { get; set; } = "iletisim";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "a";
        output.TagMode = TagMode.StartTagAndEndTag;

        var adres = $"{Hesap}@{AlanAdi}";
        output.Attributes.SetAttribute("href", $"mailto:{adres}");
        output.Content.SetContent(adres);
    }
}
