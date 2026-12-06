using Avalonia;
using Agentstrap.UI;

namespace Agentstrap;
internal static class AppEntry
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<AgentstrapApp>().UsePlatformDetect().WithInterFont().LogToTrace();
}
