using AtomUI;
using AtomUI.Desktop.Controls.Themes.AntDesign;
using AtomUI.DesignLanguages.AntDesign;
using AtomUI.Theme;
using MaterialGallery.Workspace.Views;
using Window = Avalonia.Controls.Window;

namespace MaterialGallery.Desktop;

public partial class GalleryApplication : BaseGalleryApplication
{
    public GalleryApplication()
    {
        Name = "Material Icons Gallery";
    }
    public static void Configure(IAtomUIBuilder builder)
    {
        BaseGalleryApplication.ConfigureCore(builder);
        builder.UseAntDesign(static language => language.AddDesktopControls());
        builder.WithInitialTheme(ThemeSelection.Of<AntDesignLanguage>().WithTheme(AntDesignThemes.DaybreakBlue));
        builder.UseMainWindow(static _ => Task.FromResult<Window>(new WorkspaceWindow()));
    }
}
