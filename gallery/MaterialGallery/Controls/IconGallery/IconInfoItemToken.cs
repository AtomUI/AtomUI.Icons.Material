using AtomUI.Theme.DesignTokens;

namespace MaterialGallery.Controls;

[ControlDesignToken]
internal sealed partial class IconInfoItemToken : AbstractControlDesignToken
{
    public partial double GalleryIconSize { get; set; }
    public partial double InfoItemSize { get; set; }
}
