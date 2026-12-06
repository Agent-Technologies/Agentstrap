using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Agentstrap.Core;
using Agentstrap.Platform;
using Agentstrap.UI.Views;

namespace Agentstrap.UI;
public sealed class AgentstrapApp : Application
{
    public static AgentstrapStore Store { get; private set; } = null!;
    public static IDesktopPlatform Platform { get; private set; } = null!;
    public static bool IsLight { get; private set; }
    public static void SetTheme(bool light)
    {
        IsLight = light;
        if (Current is not null)
        {
            Current.RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark;
            MainWindow.Instance?.ApplyTheme();
        }
    }
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
        Styles.Add(new Style(x => x.OfType<TextBlock>()) { Setters = { new Setter(TextBlock.FontFamilyProperty, new FontFamily("avares://Agentstrap.UI/Assets/Rubik-VariableFont_wght.ttf#Rubik")) } });
        Styles.Add(new Style(x => x.OfType<Button>().Class("nav")) { Setters = { new Setter(Button.HorizontalContentAlignmentProperty, Avalonia.Layout.HorizontalAlignment.Left), new Setter(Button.PaddingProperty, new Thickness(13, 7)), new Setter(Button.BackgroundProperty, Brushes.Transparent), new Setter(Button.ForegroundProperty, Brush.Parse("#CBD5CC")), new Setter(Button.BorderBrushProperty, Brushes.Transparent), new Setter(Button.BorderThicknessProperty, new Thickness(1)), new Setter(Button.CornerRadiusProperty, new CornerRadius(11)), new Setter(Button.MinHeightProperty, 36d), new Setter(Button.MarginProperty, new Thickness(2, 1)) } });
        Styles.Add(new Style(x => x.OfType<Button>().Class("navGroup")) { Setters = { new Setter(Button.HorizontalContentAlignmentProperty, Avalonia.Layout.HorizontalAlignment.Left), new Setter(Button.PaddingProperty, new Thickness(11, 5)), new Setter(Button.MinHeightProperty, 30d), new Setter(Button.BackgroundProperty, Brushes.Transparent), new Setter(Button.ForegroundProperty, Brush.Parse("#8F9C92")), new Setter(Button.BorderBrushProperty, Brushes.Transparent), new Setter(Button.BorderThicknessProperty, new Thickness(0)), new Setter(Button.CornerRadiusProperty, new CornerRadius(8)), new Setter(Button.FontSizeProperty, 10d), new Setter(Button.FontWeightProperty, FontWeight.SemiBold), new Setter(Button.MarginProperty, new Thickness(2, 4)) } });
        Styles.Add(new Style(x => x.OfType<Button>().Class("footer")) { Setters = { new Setter(Button.PaddingProperty, new Thickness(15, 8)), new Setter(Button.MinHeightProperty, 38d), new Setter(Button.CornerRadiusProperty, new CornerRadius(12)), new Setter(Button.BackgroundProperty, Brush.Parse("#242B25")), new Setter(Button.ForegroundProperty, Brush.Parse("#DCE5DD")), new Setter(Button.BorderBrushProperty, Brush.Parse("#354037")), new Setter(Button.BorderThicknessProperty, new Thickness(1)) } });
        Styles.Add(new Style(x => x.OfType<Button>().Class("primary")) { Setters = { new Setter(Button.BackgroundProperty, Brush.Parse("#317747")), new Setter(Button.ForegroundProperty, Brush.Parse("#F3FFF5")), new Setter(Button.BorderBrushProperty, Brush.Parse("#4A9961")), new Setter(Button.FontWeightProperty, FontWeight.SemiBold) } });
        Store = new AgentstrapStore(); Platform = new LinuxPlatform();
        var light = Store.LoadSettings().Theme.Equals("Light", StringComparison.OrdinalIgnoreCase); IsLight = light; RequestedThemeVariant = light ? ThemeVariant.Light : ThemeVariant.Dark;
    }
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) desktop.MainWindow = new MainWindow();
        base.OnFrameworkInitializationCompleted();
    }
}
