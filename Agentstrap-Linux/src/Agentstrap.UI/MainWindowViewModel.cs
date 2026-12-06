using CommunityToolkit.Mvvm.ComponentModel;

namespace Agentstrap.UI;

/// <summary>Observable shell state shared by the Avalonia navigation and status bar.</summary>
public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] private string pageTitle = "Overview";
    [ObservableProperty] private string status = "Ready";

    public void Navigate(string page) => PageTitle = page;
}
