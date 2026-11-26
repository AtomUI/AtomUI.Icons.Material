using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace MaterialGallery.Controls;

[ControlTokenRule]
internal sealed class IconGalleryTokenRule : IControlTokenRule<LanguageDesignToken, IconGalleryToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context, ControlTokenTarget<IconGalleryToken> target)
    {
        var margin = target.Global.UniformlyMarginXS;
        target.Own.SearchInputMargin = new Thickness(0, margin, margin, margin);
    }
}
