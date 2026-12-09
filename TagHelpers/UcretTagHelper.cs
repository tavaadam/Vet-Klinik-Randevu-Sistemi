using Microsoft.AspNetCore.Razor.TagHelpers;

namespace VetKlinikRandevuSistemi.TagHelpers;

// Kullanim: <ucret tutar="@Model.Ucret" />
public class UcretTagHelper : TagHelper
{
    public decimal Tutar { get; set; }
    public string Birim { get; set; } = "TL";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "fw-bold text-primary");
        output.Content.SetContent($"{Tutar:N2} {Birim}");
    }
}
