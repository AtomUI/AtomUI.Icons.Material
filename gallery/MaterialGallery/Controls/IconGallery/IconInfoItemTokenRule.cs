using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace MaterialGallery.Controls;

[ControlTokenRule]
internal sealed class IconInfoItemTokenRule : IControlTokenRule<LanguageDesignToken, IconInfoItemToken>
{
    public void Apply(in TokenEvaluationContext<LanguageDesignToken> context, ControlTokenTarget<IconInfoItemToken> target)
    {
        target.Own.GalleryIconSize = 48;
        target.Own.InfoItemSize = 150;
    }
}
