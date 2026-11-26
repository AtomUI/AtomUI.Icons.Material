using AtomUI;
using AtomUI.Generated.MaterialGallery;

namespace MaterialGallery;

public static class ThemeManagerBuilderExtensions
{
    public static IAtomUIBuilder UseGalleryControls(this IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        GeneratedControlTokenRuleRegistration.Register(builder.Theme);
        return PackageMetadata.Definition.Register(builder);
    }
}
