using AtomUI.Theme.DesignTokens;
using Avalonia;

namespace MaterialGallery.Controls;

[ControlDesignToken]
internal sealed partial class IconGalleryToken : AbstractControlDesignToken
{
    public partial Thickness SearchInputMargin { get; set; }
}
