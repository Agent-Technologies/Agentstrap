using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Agentstrap.Core;
using Agentstrap.Platform;
using Agentstrap.UI;

namespace Agentstrap.UI.Views;

public sealed partial class MainWindow : Window
{
    public static MainWindow? Instance { get; private set; }
    private readonly StackPanel _content;
    private readonly TextBlock _title, _runtimeSummary;
    private string? _selectedPlaceId;
    private readonly Random _random = new();
    private readonly Dictionary<string, Button> _navigation = new(StringComparer.OrdinalIgnoreCase);

    public MainWindowViewModel ViewModel { get; } = new();

    public MainWindow()
    {
        Instance = this;
        InitializeComponent();
        DataContext = ViewModel;
        _content = this.FindControl<StackPanel>("ContentPanel")!;
        _title = this.FindControl<TextBlock>("PageTitle")!;
        _runtimeSummary = this.FindControl<TextBlock>("RuntimeSummary")!;
        string[] navTags = ["dashboard", "roulette", "experiences", "notifications", "analytics", "sidequest", "integrations", "bootstrapper", "mods", "fastflags", "qol", "extensions", "globalsettings", "appearance", "shortcuts", "updates", "diagnostics", "deployment", "advanced", "install", "settings", "profiles", "accounts", "about"];
        foreach (var tag in navTags)
            if (this.FindControl<Button>($"Nav_{tag}") is { } button) _navigation[tag] = button;
        this.FindControl<TextBlock>("VersionText")!.Text = "V0.1.0 · Pre-Alpha";
        ApplyTheme();
        ShowPage("dashboard");
        _ = RefreshRuntimeStatusAsync();
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    public void ApplyTheme()
    {
        var light = AgentstrapApp.IsLight;
        Background = Brush.Parse(light ? "#F1F4F1" : "#171B18");
        this.FindControl<Border>("Sidebar")!.Background = Brush.Parse(light ? "#FFFFFF" : "#1B201C");
        this.FindControl<Border>("Header")!.BorderBrush = Brush.Parse(light ? "#D7DFD9" : "#2B332D");
        this.FindControl<Border>("CompatibilityCard")!.Background = Brush.Parse(light ? "#EAF2EC" : "#202720");
        this.FindControl<Border>("FooterBar")!.Background = Brush.Parse(light ? "#F1F4F1" : "#171B18");
        foreach (var button in _navigation.Values)
        {
            var selected = string.Equals(button.Tag?.ToString(), _activeTag, StringComparison.OrdinalIgnoreCase);
            button.Background = Brush.Parse(selected ? (light ? "#E2F0E5" : "#26362A") : (light ? "#FFFFFF" : "Transparent"));
            button.Foreground = Brush.Parse(light ? "#202A23" : "#D6DFD7");
            button.BorderBrush = Brush.Parse(selected ? (light ? "#A7D0AE" : "#3E6548") : "Transparent");
        }
        if (_content is not null && _title is not null) ShowPage(_activeTag);
    }

    private string _activeTag = "dashboard";
    private void Navigation_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag }) ShowPage(tag);
    }

    private void ToggleGroup_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string data } button) return;
        var parts = data.Split('|', 2);
        if (parts.Length != 2 || this.FindControl<StackPanel>(parts[0]) is not { } panel) return;
        panel.IsVisible = !panel.IsVisible;
        button.Content = $"{parts[1]}  {(panel.IsVisible ? "⌃" : "⌄")}";
    }

    private void ExpandGroup(string panelName, string headerName, string header)
    {
        if (this.FindControl<StackPanel>(panelName) is { } panel && this.FindControl<Button>(headerName) is { } button)
        {
            panel.IsVisible = true;
            button.Content = $"{header}  ⌃";
        }
    }

    private void ShowPage(string tag)
    {
        _activeTag = tag;
        _content.Children.Clear();
        var title = tag switch
        {
            "dashboard" => "Home", "roulette" => "Game Roulette", "experiences" => "Experience Records",
            "notifications" => "Notification Center", "analytics" => "Roblox Analytics", "sidequest" => "Sidequest Generator",
            "integrations" => "Integrations", "bootstrapper" => "Behaviour", "mods" => "Mods", "fastflags" => "Fast Flags",
            "qol" => "Quality of Life", "extensions" => "Extensions", "globalsettings" => "Global Settings", "appearance" => "Appearance",
            "shortcuts" => "Shortcuts", "updates" => "Updates", "diagnostics" => "Diagnostics", "deployment" => "Deployment",
            "advanced" => "Advanced", "install" => "Install", "settings" => "Agentstrap Settings", "profiles" => "Profiles",
            "accounts" => "Accounts", "about" => "About", _ => "Home"
        };
        _title.Text = title;
        ViewModel.Navigate(title);
        foreach (var button in _navigation.Values)
        {
            var selected = string.Equals(button.Tag?.ToString(), tag, StringComparison.OrdinalIgnoreCase);
            button.Background = Brush.Parse(selected ? (AgentstrapApp.IsLight ? "#E2F0E5" : "#26362A") : (AgentstrapApp.IsLight ? "#FFFFFF" : "Transparent"));
            button.Foreground = Brush.Parse(AgentstrapApp.IsLight ? "#202A23" : "#D6DFD7");
            button.BorderBrush = Brush.Parse(selected ? (AgentstrapApp.IsLight ? "#A7D0AE" : "#3E6548") : "Transparent");
        }

        if (tag is "roulette" or "experiences" or "notifications" or "analytics" or "sidequest") ExpandGroup("DiscoverPanel", "Group_discover", "PLAY & DISCOVER");
        if (tag is "integrations" or "bootstrapper" or "mods" or "fastflags" or "qol" or "extensions" or "globalsettings" or "appearance") ExpandGroup("CustomizePanel", "Group_customize", "CUSTOMIZE");
        if (tag is "shortcuts" or "updates" or "diagnostics" or "deployment" or "advanced") ExpandGroup("ToolsPanel", "Group_tools", "TOOLS");
        if (tag is "install" or "settings" or "profiles" or "accounts" or "about") ExpandGroup("AgentstrapPanel", "Group_agentstrap", "AGENTSTRAP");

        switch (tag)
        {
            case "dashboard": Dashboard(); break;
            case "experiences": Experiences(); break;
            case "roulette": Roulette(); break;
            case "sidequest": Sidequest(); break;
            case "mods": Mods(); break;
            case "fastflags": Flags(); break;
            case "extensions": Extensions(); break;
            case "notifications": Notifications(); break;
            case "analytics": Analytics(); break;
            case "integrations": Integrations(); break;
            case "bootstrapper": Behaviour(); break;
            case "qol": QualityOfLife(); break;
            case "globalsettings": GlobalSettings(); break;
            case "appearance": Appearance(); break;
            case "shortcuts": Shortcuts(); break;
            case "updates": Updates(); break;
            case "diagnostics": _ = DiagnosticsAsync(); break;
            case "deployment": Deployment(); break;
            case "advanced": Advanced(); break;
            case "profiles": Profiles(); break;
            case "accounts": Accounts(); break;
            case "settings": Settings(); break;
            case "install": Install(); break;
            case "about": About(); break;
            default: FeatureStatusPage(tag, title); break;
        }
    }

    private void Dashboard()
    {
        _content.Children.Add(Hero("Welcome to Agentstrap", "Launch, update and customize Roblox from one place."));
        var launchGrid = new Grid { ColumnDefinitions = new ColumnDefinitions("*,12,*") };
        var player = Button("Launch Roblox Player", async () => await LaunchPlayerAsync(_selectedPlaceId), primary: true);
        var studio = Button("Launch Roblox Studio", async () => await LaunchStudioAsync());
        launchGrid.Children.Add(player); Grid.SetColumn(studio, 2); launchGrid.Children.Add(studio);
        _content.Children.Add(Section("Launch")); _content.Children.Add(launchGrid);
        var records = AgentstrapApp.Store.LoadExperiences();
        var runtime = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        runtime.Children.Add(Card(_playerStatus, "SOBER PLAYER RUNTIME")); runtime.Children.Add(Card(_studioStatus, "VINEGAR STUDIO RUNTIME")); runtime.Children.Add(Card(records.Count.ToString(), "EXPERIENCE RECORDS"));
        _content.Children.Add(Section("Status")); _content.Children.Add(runtime);
        var tools = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        tools.Children.Add(Button("Experience Records", () => ShowPage("experiences")));
        tools.Children.Add(Button("Profiles", () => ShowPage("profiles")));
        tools.Children.Add(Button("Game Roulette", () => ShowPage("roulette")));
        tools.Children.Add(Button("Sidequest Generator", () => ShowPage("sidequest")));
        _content.Children.Add(Section("Tools")); _content.Children.Add(Card(tools));
        var lowerTools = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        lowerTools.Children.Add(Button("Mods", () => ShowPage("mods")));
        lowerTools.Children.Add(Button("Global Settings", () => ShowPage("globalsettings")));
        lowerTools.Children.Add(Button("Fast Flags", () => ShowPage("fastflags")));
        lowerTools.Children.Add(Button("Refresh status", async () => await RefreshRuntimeStatusAsync()));
        _content.Children.Add(lowerTools);
    }

    private void Experiences()
    {
        _content.Children.Add(Hero("Experience Records", "A local library of experiences you launch through Agentstrap or add yourself."));
        var id = new TextBox { Watermark = "Roblox URL or place ID", Width = 300 };
        var name = new TextBox { Watermark = "Experience name (optional)", Width = 260 };
        var add = Button("Add experience", () =>
        {
            if (!AgentstrapStore.TryGetPlaceId(id.Text ?? "", out var placeId)) { SetStatus("Enter a Roblox URL or numeric place ID."); return; }
            var rows = AgentstrapApp.Store.LoadExperiences();
            if (!rows.Any(x => x.PlaceId == placeId)) rows.Add(new ExperienceRecord { PlaceId = placeId, Name = string.IsNullOrWhiteSpace(name.Text) ? $"Place {placeId}" : name.Text! });
            AgentstrapApp.Store.SaveExperiences(rows); ShowPage("experiences"); SetStatus("Experience added to your library.");
        }, primary: true);
        _content.Children.Add(Row(id, name, add));
        var rows = AgentstrapApp.Store.LoadExperiences().OrderByDescending(x => x.LastLaunchedUtc ?? x.AddedUtc).ToList();
        foreach (var item in rows)
        {
            var body = new StackPanel { Spacing = 7 };
            body.Children.Add(new TextBlock { Text = item.Name, FontSize = 17, FontWeight = FontWeight.SemiBold });
            body.Children.Add(Hint($"Place {item.PlaceId}  ·  {item.LaunchCount} launches  ·  {(item.Favorite ? "★ Favorite" : "Not favorited")}"));
            var actions = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
            actions.Children.Add(Button(item.Favorite ? "Unfavorite" : "Favorite", () => UpdateExperience(item.PlaceId, x => x.Favorite = !x.Favorite)));
            actions.Children.Add(Button("Open Roblox page", async () => await AgentstrapApp.Platform.OpenUriAsync($"https://www.roblox.com/games/{item.PlaceId}")));
            actions.Children.Add(Button("Launch", async () => await LaunchPlayerAsync(item.PlaceId), primary: true));
            body.Children.Add(actions); _content.Children.Add(Card(body));
        }
        if (rows.Count == 0) _content.Children.Add(Hint("No records yet. Add an experience or launch one from a Roblox place link."));
    }

    private void Roulette()
    {
        _content.Children.Add(Hero("Game Roulette", "Pick a game from your saved experience library."));
        var result = new TextBlock { Text = "Roll to choose your next game", FontSize = 22, FontWeight = FontWeight.SemiBold, MinHeight = 70 };
        _content.Children.Add(Card(result));
        _content.Children.Add(Button("Roll", () =>
        {
            var choices = AgentstrapApp.Store.LoadExperiences();
            if (choices.Count == 0) { result.Text = "Add experiences on the Experience Records page first."; return; }
            var choice = choices[_random.Next(choices.Count)]; _selectedPlaceId = choice.PlaceId; result.Text = $"{choice.Name}\nPlace {choice.PlaceId}";
            var settings = AgentstrapApp.Store.LoadSettings(); settings.RouletteHistory.Insert(0, choice.PlaceId); settings.RouletteHistory = settings.RouletteHistory.Take(20).ToList(); AgentstrapApp.Store.SaveSettings(settings);
        }, primary: true));
        _content.Children.Add(Button("Launch selected experience with Sober", async () => await LaunchPlayerAsync(_selectedPlaceId), primary: true));
        _content.Children.Add(Button("Add experiences to the library", () => ShowPage("experiences")));
    }

    private void Sidequest()
    {
        _content.Children.Add(Hero("Sidequest Generator", "Try a small challenge to make your next Roblox session different."));
        var prompt = new TextBlock { Text = "Ready for a prompt?", FontSize = 22, TextWrapping = TextWrapping.Wrap, MinHeight = 90 };
        _content.Children.Add(Card(prompt));
        var prompts = new[] { "Try a genre you rarely play.", "Invite a friend to choose your next experience.", "Play for 20 minutes without switching games.", "Find a new favorite and add it to your records.", "Revisit an experience you have not opened in a while.", "Roll Game Roulette and play the result." };
        _content.Children.Add(Button("Generate sidequest", () => prompt.Text = prompts[_random.Next(prompts.Length)], primary: true));
    }

    private void Mods()
    {
        var path = AgentstrapApp.Store.ModsDirectory;
        _content.Children.Add(Hero("Mods", "Manage files in your local Agentstrap mod workspace. Copying files into Sober or Vinegar is not supported."));
        _content.Children.Add(Card($"Mod directory\n{path}\n\nFiles: {Directory.GetFiles(path).Length}"));
        _content.Children.Add(Button("Add mod files…", async () =>
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Add mod files", AllowMultiple = true });
            foreach (var file in files)
            {
                var basePath = Path.Combine(path, Path.GetFileName(file.Name)); var dest = basePath; var n = 1;
                while (File.Exists(dest)) { var stem = Path.GetFileNameWithoutExtension(basePath); var ext = Path.GetExtension(basePath); dest = Path.Combine(path, $"{stem} ({n++}){ext}"); }
                await using var source = await file.OpenReadAsync(); await using var target = File.Create(dest); await source.CopyToAsync(target);
            }
            SetStatus($"Added {files.Count} file(s) to the mod workspace."); ShowPage("mods");
        }, primary: true));
        _content.Children.Add(Button("Open mod directory", async () => await AgentstrapApp.Platform.OpenUriAsync(new Uri(path).AbsoluteUri)));
    }

    private void Flags()
    {
        _content.Children.Add(Hero("Fast Flags", "Edit a JSON draft. Agentstrap does not apply these settings to Sober or Vinegar."));
        var editor = new TextBox { AcceptsReturn = true, MinHeight = 260, FontFamily = new FontFamily("monospace"), Text = File.Exists(AgentstrapApp.Store.FlagsPath) ? File.ReadAllText(AgentstrapApp.Store.FlagsPath) : "{\n  \"FFlagDebugGraphicsPreferVulkan\": \"True\"\n}" };
        _content.Children.Add(Card(editor));
        _content.Children.Add(Button("Save JSON draft", () =>
        {
            try { using var _ = System.Text.Json.JsonDocument.Parse(editor.Text ?? "{}"); File.WriteAllText(AgentstrapApp.Store.FlagsPath, editor.Text ?? "{}"); SetStatus("Saved fast-flag draft."); }
            catch (Exception ex) { SetStatus($"Invalid JSON: {ex.Message}"); }
        }, primary: true));
    }

    private void Extensions() => _content.Children.Add(Hero("Extensions", "Windows extension overlays target the Windows Roblox client. Linux extension installation and activation are not supported."));

    private void Settings()
    {
        _content.Children.Add(Hero("Agentstrap Settings", "Appearance and Linux runtime status."));
        _content.Children.Add(Section("Appearance"));
        var theme = Button(AgentstrapApp.IsLight ? "Switch to dark theme" : "Switch to light theme", () =>
        {
            var settings = AgentstrapApp.Store.LoadSettings(); settings.Theme = AgentstrapApp.IsLight ? "Dark" : "Light"; AgentstrapApp.Store.SaveSettings(settings); AgentstrapApp.SetTheme(settings.Theme == "Light");
        }); _content.Children.Add(theme);
        _content.Children.Add(Section("Roblox runtimes"));
        _content.Children.Add(Hint("Installed means the Flatpak runtime is present; it does not confirm Roblox has completed setup inside Sober or Studio inside Vinegar. A Windows Agentstrap install is separate and cannot be reused by Sober."));
        _content.Children.Add(Card("Sober Player\nFlatpak ID: org.vinegarhq.Sober\nStatus: " + _playerStatus));
        _content.Children.Add(Card("Vinegar Studio\nFlatpak ID: org.vinegarhq.Vinegar\nStatus: " + _studioStatus));
        _content.Children.Add(Button("Refresh runtime status", async () => await RefreshRuntimeStatusAsync()));
        _content.Children.Add(Button("Runtime installation instructions", () => ShowPage("install")));
    }

    private void Install()
    {
        _content.Children.Add(Hero("Linux Runtime Setup", "Install the community Roblox Player and Studio runtimes with Flatpak."));
        _content.Children.Add(Section("Roblox Player · Sober"));
        _content.Children.Add(Card("flatpak install flathub org.vinegarhq.Sober\n\nSober uses a dedicated Linux runtime to run Roblox experiences."));
        _content.Children.Add(Section("Roblox Studio · Vinegar"));
        _content.Children.Add(Card("flatpak install flathub org.vinegarhq.Vinegar\n\nVinegar manages the Wine environment and Roblox Studio setup."));
        _content.Children.Add(Hint("The Linux edition cannot reuse Roblox files installed by Windows Agentstrap. Sober keeps its own Roblox runtime, so it may ask to set up Roblox the first time. Complete that setup in Sober; later launches will reuse it. Vinegar similarly manages its own Studio setup. Installation is optional and remains under your control."));
        _content.Children.Add(Button("Refresh runtime status", async () => await RefreshRuntimeStatusAsync(), primary: true));
    }

    private void About()
    {
        _content.Children.Add(Hero("Agentstrap Linux", "A Linux desktop companion inspired by the Windows Agentstrap experience."));
        _content.Children.Add(Card("V0.1.0 · Linux Pre-Alpha\nAvalonia UI · .NET 10\n\nRoblox Player: Sober\nRoblox Studio: Vinegar"));
    }

    private void Notifications()
    {
        _content.Children.Add(Hero("Notification Center", "Local activity from this Agentstrap installation."));
        var items = AgentstrapApp.Store.LoadNotifications().OrderByDescending(x => x.CreatedUtc).ToList();
        _content.Children.Add(Row(Button("Clear history", () => { AgentstrapApp.Store.SaveNotifications([]); ShowPage("notifications"); }), Button("Add a test note", () => { AddNotification("Notification center is working."); ShowPage("notifications"); })));
        foreach (var item in items.Take(100)) _content.Children.Add(Card($"{item.Kind} · {item.CreatedUtc.ToLocalTime():g}\n{item.Message}"));
        if (items.Count == 0) _content.Children.Add(Hint("No local notifications yet. Launch results and app actions are recorded here."));
    }

    private void Analytics()
    {
        var rows = AgentstrapApp.Store.LoadExperiences();
        var total = rows.Sum(x => x.LaunchCount);
        var recent = rows.Where(x => x.LastLaunchedUtc >= DateTime.UtcNow.AddDays(-7)).Sum(x => x.LaunchCount);
        _content.Children.Add(Hero("Roblox Analytics", "A private summary calculated from this device’s experience records. Sober and Vinegar do not expose session duration to Agentstrap."));
        _content.Children.Add(Row(Card(total.ToString(), "RECORDED LAUNCHES"), Card(recent.ToString(), "LAUNCHES · LAST 7 DAYS"), Card(rows.Count.ToString(), "SAVED EXPERIENCES")));
        _content.Children.Add(Section("Most launched"));
        foreach (var item in rows.OrderByDescending(x => x.LaunchCount).Take(10)) _content.Children.Add(Card($"{item.Name} · {item.LaunchCount} launches\nPlace {item.PlaceId}"));
        if (rows.Count == 0) _content.Children.Add(Hint("Add or launch experiences to start building this local summary."));
    }

    private void Integrations()
    {
        var settings = AgentstrapApp.Store.LoadSettings();
        _content.Children.Add(Hero("Integrations", "Set an experience to open automatically when you launch Roblox Player."));
        var place = new TextBox { Watermark = "Place ID or Roblox experience URL", Width = 360, Text = settings.AutoJoinPlaceId };
        _content.Children.Add(Row(place, Button("Save auto-join", () =>
        {
            var value = place.Text?.Trim() ?? "";
            if (value.Length > 0 && !AgentstrapStore.TryGetPlaceId(value, out value)) { SetStatus("Enter a valid Roblox place ID or URL."); return; }
            settings.AutoJoinPlaceId = value; AgentstrapApp.Store.SaveSettings(settings); SetStatus(value.Length == 0 ? "Auto-join cleared." : "Auto-join place saved.");
        }, primary: true)));
        _content.Children.Add(Hint("Linux activity tracking, overlays, and server notifications require access that Sober and Vinegar do not provide. Agentstrap does not collect account or network details."));
    }

    private void Behaviour()
    {
        var settings = AgentstrapApp.Store.LoadSettings();
        _content.Children.Add(Hero("Behaviour", "Choose what Agentstrap does when you start Roblox."));
        var autoJoin = new TextBox { Watermark = "Optional place ID or Roblox URL", Width = 380, Text = settings.AutoJoinPlaceId };
        var confirm = new CheckBox { Content = "Confirm before launching", IsChecked = settings.ConfirmLaunch };
        _content.Children.Add(Row(confirm)); _content.Children.Add(Section("Player auto-join")); _content.Children.Add(Row(autoJoin));
        _content.Children.Add(Button("Save behaviour", () =>
        {
            var placeText = autoJoin.Text?.Trim() ?? "";
            if (placeText.Length > 0 && !AgentstrapStore.TryGetPlaceId(placeText, out placeText)) { SetStatus("Enter a valid Roblox place ID or URL."); return; }
            settings.AutoJoinPlaceId = placeText; settings.ConfirmLaunch = confirm.IsChecked == true; AgentstrapApp.Store.SaveSettings(settings); SetStatus("Launch behaviour saved.");
        }, primary: true));
        _content.Children.Add(Hint("Sober accepts Roblox experience links for auto-join. Arbitrary Windows client arguments, reinstall controls, and background update controls cannot be applied to the Sober runtime."));
    }

    private void QualityOfLife()
    {
        var settings = AgentstrapApp.Store.LoadSettings();
        _content.Children.Add(Hero("Quality of Life", "Small Agentstrap preferences for this desktop."));
        var startup = new CheckBox { Content = "Check for updates on startup", IsChecked = settings.CheckUpdatesOnStartup };
        var minimized = new CheckBox { Content = "Start minimized (available when autostart is configured)", IsChecked = settings.StartMinimized };
        _content.Children.Add(Row(startup)); _content.Children.Add(Row(minimized));
        _content.Children.Add(Button("Save preferences", () => { settings.CheckUpdatesOnStartup = startup.IsChecked == true; settings.StartMinimized = minimized.IsChecked == true; AgentstrapApp.Store.SaveSettings(settings); SetStatus("Preferences saved."); }, primary: true));
        _content.Children.Add(Hint("Startup behavior is stored as a preference; this build does not install an autostart entry automatically."));
    }

    private void GlobalSettings()
    {
        _content.Children.Add(Hero("Global Settings", "Linux edition preferences are stored under your XDG configuration directory."));
        _content.Children.Add(Card($"Configuration\n{AgentstrapApp.Store.DataDirectory}\n\nExperience records\n{Path.Combine(AgentstrapApp.Store.DataDirectory, "experiences.json")}\n\nFast Flags draft\n{AgentstrapApp.Store.FlagsPath}"));
        _content.Children.Add(Hint("Roblox GlobalBasicSettings are not edited. Sober and Vinegar keep their own runtime configuration, so Windows client settings cannot safely be applied here."));
        _content.Children.Add(Button("Open configuration folder", async () => await AgentstrapApp.Platform.OpenUriAsync(new Uri(AgentstrapApp.Store.DataDirectory).AbsoluteUri)));
    }

    private void Appearance()
    {
        _content.Children.Add(Hero("Appearance", "Choose a comfortable color theme."));
        _content.Children.Add(Button("Switch to light theme", () => SetTheme(true)));
        _content.Children.Add(Button("Switch to dark theme", () => SetTheme(false)));
    }

    private async void Shortcuts()
    {
        _content.Children.Add(Hero("Desktop Shortcuts", "Create a launcher in your XDG Desktop folder."));
        _content.Children.Add(Hint("A shortcut only opens Agentstrap; Roblox still launches through Sober or Vinegar."));
        _content.Children.Add(Button("Create desktop shortcut", () =>
        {
            try
            {
                var desktop = Environment.GetEnvironmentVariable("XDG_DESKTOP_DIR");
                if (string.IsNullOrWhiteSpace(desktop)) desktop = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Desktop");
                Directory.CreateDirectory(desktop);
                var path = Path.Combine(desktop, "Agentstrap.desktop");
                if (File.Exists(path)) path = Path.Combine(desktop, $"Agentstrap-{DateTime.Now:yyyyMMdd-HHmmss}.desktop");
                var executable = Path.Combine(AppContext.BaseDirectory, "Agentstrap");
                File.WriteAllText(path, $"[Desktop Entry]\nType=Application\nName=Agentstrap\nComment=Roblox launcher for Linux\nExec=\"{executable.Replace("\\", "\\\\").Replace("\"", "\\\"")}\nIcon=applications-games\nTerminal=false\nCategories=Game;Utility;\n");
                if (OperatingSystem.IsLinux()) File.SetUnixFileMode(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute | UnixFileMode.GroupRead | UnixFileMode.GroupExecute | UnixFileMode.OtherRead | UnixFileMode.OtherExecute);
                SetStatus($"Shortcut created: {path}");
            }
            catch (Exception ex) { SetStatus($"Could not create shortcut: {ex.Message}"); }
        }, primary: true));
        await Task.CompletedTask;
    }

    private void Updates()
    {
        _content.Children.Add(Hero("Updates", "Linux Pre-Alpha builds do not have an automatic update service."));
        _content.Children.Add(Card("Installed build\nV0.1.0 · Linux Pre-Alpha\n\nUpdate status\nNo update feed configured"));
        _content.Children.Add(Hint("Use the installation source that provided this build to get updates. The Linux app will not replace files automatically."));
    }

    private async Task DiagnosticsAsync()
    {
        _content.Children.Add(Hero("Diagnostics", "Checks for the basic Linux components Agentstrap needs."));
        _content.Children.Add(Hint("Checking Flatpak runtimes…"));
        var results = new List<string>();
        try { var path = Path.Combine(AgentstrapApp.Store.DataDirectory, $".diagnostics-{Guid.NewGuid():N}"); await File.WriteAllTextAsync(path, "ok"); File.Delete(path); results.Add("Configuration folder: writable"); } catch (Exception ex) { results.Add($"Configuration folder: {ex.Message}"); }
        var flatpak = await AgentstrapApp.Platform.IsFlatpakAppInstalledAsync("org.freedesktop.Platform");
        results.Add($"Flatpak: {(flatpak ? "available" : "not detected (runtime checks may still work)")}");
        results.Add($"Sober Player: {_playerStatus}"); results.Add($"Vinegar Studio: {_studioStatus}");
        results.Add($"Desktop session: {Environment.GetEnvironmentVariable("XDG_CURRENT_DESKTOP") ?? "unknown"}");
        foreach (var line in results) _content.Children.Add(Card(line));
        _content.Children.Add(Button("Refresh diagnostics", () => ShowPage("diagnostics")));
    }

    private void Deployment()
    {
        _content.Children.Add(Hero("Deployment", "Roblox client deployment controls depend on the runtime."));
        _content.Children.Add(Card($"Player runtime\nSober · {_playerStatus}\n\nStudio runtime\nVinegar · {_studioStatus}"));
        _content.Children.Add(Hint("Roblox release channels, version pinning, and client file management are not exposed through these Linux runtimes. Agentstrap does not modify their managed files."));
        _content.Children.Add(Button("Refresh runtime status", async () => await RefreshRuntimeStatusAsync()));
    }

    private void Advanced()
    {
        _content.Children.Add(Hero("Advanced", "Review local data locations and export a backup of Agentstrap configuration."));
        _content.Children.Add(Card($"Config: {AgentstrapApp.Store.DataDirectory}\nUser data: {AgentstrapApp.Store.UserDataDirectory}\nMods: {AgentstrapApp.Store.ModsDirectory}"));
        _content.Children.Add(Button("Export configuration backup…", async () =>
        {
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Export Agentstrap backup", SuggestedFileName = "agentstrap-backup.json", FileTypeChoices = [new FilePickerFileType("JSON") { Patterns = ["*.json"] }] });
            if (file is null) return;
            var backup = new { Settings = AgentstrapApp.Store.LoadSettings(), Experiences = AgentstrapApp.Store.LoadExperiences(), Notifications = AgentstrapApp.Store.LoadNotifications(), FastFlags = File.Exists(AgentstrapApp.Store.FlagsPath) ? File.ReadAllText(AgentstrapApp.Store.FlagsPath) : "{}" };
            await File.WriteAllTextAsync(file.Path.LocalPath, System.Text.Json.JsonSerializer.Serialize(backup, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })); SetStatus("Configuration backup exported.");
        }, primary: true));
        _content.Children.Add(Hint("The backup contains Agentstrap settings and experience records. It does not contain Roblox credentials."));
    }

    private void Profiles()
    {
        _content.Children.Add(Hero("Profiles", "Save and switch between local Agentstrap preference snapshots."));
        var name = new TextBox { Watermark = "Profile name", Width = 260 };
        _content.Children.Add(Row(name, Button("Save current profile", () =>
        {
            var label = name.Text?.Trim() ?? ""; if (label.Length == 0) { SetStatus("Enter a profile name."); return; }
            try { var path = ProfilePath(label); File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(new ProfileSnapshot { Settings = AgentstrapApp.Store.LoadSettings(), Experiences = AgentstrapApp.Store.LoadExperiences() }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true })); ShowPage("profiles"); SetStatus("Profile saved."); }
            catch (Exception ex) { SetStatus(ex.Message); }
        }, primary: true)));
        foreach (var path in Directory.GetFiles(AgentstrapApp.Store.ProfilesDirectory, "*.json").OrderBy(x => x))
        {
            var profileName = Path.GetFileNameWithoutExtension(path);
            _content.Children.Add(Row(new TextBlock { Text = profileName, Width = 220, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center }, Button("Apply", () =>
            {
                try { var snapshot = System.Text.Json.JsonSerializer.Deserialize<ProfileSnapshot>(File.ReadAllText(path)); if (snapshot is null) throw new InvalidDataException("Profile file is empty."); AgentstrapApp.Store.SaveSettings(snapshot.Settings); AgentstrapApp.Store.SaveExperiences(snapshot.Experiences); SetStatus($"Applied profile: {profileName}"); }
                catch (Exception ex) { SetStatus($"Could not apply profile: {ex.Message}"); }
            }, primary: true), Button("Delete", () => { File.Delete(path); ShowPage("profiles"); })));
        }
        if (Directory.GetFiles(AgentstrapApp.Store.ProfilesDirectory, "*.json").Length == 0) _content.Children.Add(Hint("No profiles saved yet."));
    }

    private void Accounts()
    {
        _content.Children.Add(Hero("Accounts", "Sign in through the runtime you use."));
        _content.Children.Add(Card("Roblox Player\nSober handles Player sign-in and setup.\n\nRoblox Studio\nVinegar handles Studio sign-in and setup."));
        _content.Children.Add(Hint("Agentstrap does not ask for, store, or transmit your Roblox password. Account switching is managed by Sober or Vinegar."));
    }

    private sealed class ProfileSnapshot { public AgentstrapSettings Settings { get; set; } = new(); public List<ExperienceRecord> Experiences { get; set; } = []; }
    private static string ProfilePath(string name)
    {
        var safe = string.Concat(name.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) || ch == '/' || ch == '\\' ? '_' : ch)).Trim();
        if (safe.Length == 0) throw new ArgumentException("Profile name must contain a valid character.");
        return Path.Combine(AgentstrapApp.Store.ProfilesDirectory, safe + ".json");
    }
    private static void AddNotification(string message, string kind = "Info")
    {
        var notifications = AgentstrapApp.Store.LoadNotifications(); notifications.Insert(0, new LocalNotification { Message = message, Kind = kind });
        AgentstrapApp.Store.SaveNotifications(notifications.Take(100).ToList());
    }
    private void SetTheme(bool light) { var settings = AgentstrapApp.Store.LoadSettings(); settings.Theme = light ? "Light" : "Dark"; AgentstrapApp.Store.SaveSettings(settings); AgentstrapApp.SetTheme(light); }

    private void FeatureStatusPage(string tag, string title)
    {
        _content.Children.Add(Hero(title, $"{title} is part of the Windows Agentstrap navigation."));
        var detail = tag switch
        {
            "analytics" => "Session analytics and playtime tracking have not been ported yet.",
            "notifications" => "Persistent Roblox connection notifications have not been ported yet.",
            "integrations" => "Windows integrations are unavailable on Linux. Linux-specific integrations are not implemented yet.",
            "bootstrapper" => "Launch behavior currently selects Sober for Player and Vinegar for Studio.",
            "qol" => "Quality-of-life settings have not been ported yet.",
            "globalsettings" => "Roblox global settings are not currently written by the Linux edition.",
            "appearance" => "Use Agentstrap Settings to switch between dark and light themes.",
            "shortcuts" => "Desktop shortcuts are not managed yet. XDG .desktop packaging entries are provided.",
            "updates" => "Automatic updates are not configured for the Linux Pre-Alpha.",
            "diagnostics" => "Runtime status is available on Home and Agentstrap Settings.",
            "deployment" => "Roblox deployment channels are not supported by the Sober/Vinegar launch path.",
            "advanced" => "Advanced Windows-specific options have not been ported.",
            "profiles" => "Profile import and switching have not been ported yet.",
            "accounts" => "Agentstrap does not store Roblox credentials. Use the sign-in flow in Sober or Vinegar.",
            _ => "This page is a placeholder until its Linux-compatible feature is implemented."
        };
        _content.Children.Add(Card(detail));
    }

    private async Task RefreshRuntimeStatusAsync()
    {
        SetStatus("Checking Flatpak runtimes…");
        var installed = await Task.WhenAll(
            AgentstrapApp.Platform.IsFlatpakAppInstalledAsync(LinuxPlatform.SoberAppId),
            AgentstrapApp.Platform.IsFlatpakAppInstalledAsync(LinuxPlatform.VinegarAppId));
        _playerStatus = installed[0] ? "Runtime found" : "Not installed";
        _studioStatus = installed[1] ? "Runtime found" : "Not installed";
        _runtimeSummary.Text = $"Sober {(installed[0] ? "present" : "missing")} · Vinegar {(installed[1] ? "present" : "missing")}";
        SetStatus("Ready");
        if (_activeTag is "dashboard" or "settings") ShowPage(_activeTag);
    }

    private string _playerStatus = "Checking…";
    private string _studioStatus = "Checking…";

    private async Task LaunchPlayerAsync(string? placeId)
    {
        try
        {
            var settings = AgentstrapApp.Store.LoadSettings();
            placeId ??= string.IsNullOrWhiteSpace(settings.AutoJoinPlaceId) ? null : settings.AutoJoinPlaceId;
            if (settings.ConfirmLaunch && !await ConfirmLaunchAsync("Roblox Player")) return;
            await AgentstrapApp.Platform.LaunchRobloxPlayerAsync(placeId);
            if (!string.IsNullOrWhiteSpace(placeId))
            {
                var rows = AgentstrapApp.Store.LoadExperiences(); var record = rows.FirstOrDefault(x => x.PlaceId == placeId);
                if (record is not null) { record.LaunchCount++; record.LastLaunchedUtc = DateTime.UtcNow; AgentstrapApp.Store.SaveExperiences(rows); }
            }
            SetStatus("Opened Sober. If it requests Roblox setup, complete it in Sober; Windows Agentstrap installs are separate.");
            AddNotification(placeId is null ? "Roblox Player launch requested." : $"Player launch requested for place {placeId}.");
        }
        catch (Exception ex) { SetStatus(ex.Message); AddNotification(ex.Message, "Error"); }
    }

    private async Task LaunchStudioAsync()
    {
        try { if (AgentstrapApp.Store.LoadSettings().ConfirmLaunch && !await ConfirmLaunchAsync("Roblox Studio")) return; await AgentstrapApp.Platform.LaunchRobloxStudioAsync(); SetStatus("Vinegar Studio launch requested."); AddNotification("Roblox Studio launch requested."); }
        catch (Exception ex) { SetStatus(ex.Message); AddNotification(ex.Message, "Error"); }
    }

    private async Task<bool> ConfirmLaunchAsync(string target)
    {
        var dialog = new Window { Title = "Confirm launch", Width = 380, Height = 170, WindowStartupLocation = WindowStartupLocation.CenterOwner, CanResize = false };
        var layout = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 16 };
        layout.Children.Add(new TextBlock { Text = $"Launch {target} now?", FontSize = 17 });
        var buttons = Row(); var accepted = false;
        var yes = Button("Launch", () => { accepted = true; dialog.Close(); }, true);
        var no = Button("Cancel", () => dialog.Close()); buttons.Children.Add(yes); buttons.Children.Add(no); layout.Children.Add(buttons); dialog.Content = layout;
        await dialog.ShowDialog(this); return accepted;
    }

    private void LaunchPlayer_Click(object? sender, RoutedEventArgs e) => _ = LaunchPlayerAsync(_selectedPlaceId);
    private void LaunchStudio_Click(object? sender, RoutedEventArgs e) => _ = LaunchStudioAsync();
    private void Save_Click(object? sender, RoutedEventArgs e) => SetStatus("Settings are saved as you change them.");
    private void Close_Click(object? sender, RoutedEventArgs e) => Close();
    private void SetStatus(string value) => ViewModel.Status = value;
    private void UpdateExperience(string id, Action<ExperienceRecord> update) { var rows = AgentstrapApp.Store.LoadExperiences(); var item = rows.First(x => x.PlaceId == id); update(item); AgentstrapApp.Store.SaveExperiences(rows); ShowPage("experiences"); }

    private static Border Hero(string title, string description)
    {
        var body = new StackPanel { Spacing = 5 };
        body.Children.Add(new TextBlock { Text = title, FontSize = 25, FontWeight = FontWeight.SemiBold });
        body.Children.Add(Hint(description));
        return Card(body, true);
    }
    private static TextBlock Section(string title) => new() { Text = title, FontSize = 16, FontWeight = FontWeight.SemiBold, Margin = new Avalonia.Thickness(2, 7, 0, 0) };
    private static TextBlock Hint(string text) => new() { Text = text, FontSize = 12, Foreground = Brush.Parse(AgentstrapApp.IsLight ? "#536258" : "#B9C1BB"), TextWrapping = TextWrapping.Wrap };
    private static Border Card(string text, bool hero = false) => Card(new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap }, hero);
    private static Border Card(Control content, bool hero = false)
    {
        var light = AgentstrapApp.IsLight;
        return new Border { Child = content, Background = Brush.Parse(light ? "#FFFFFF" : hero ? "#202720" : "#1D231F"), BorderBrush = Brush.Parse(light ? "#D7DFD9" : "#2D382F"), BorderThickness = new Avalonia.Thickness(1), CornerRadius = new Avalonia.CornerRadius(14), Padding = new Avalonia.Thickness(19), Margin = new Avalonia.Thickness(0, 2) };
    }
    private static Border Card(string value, string label)
    {
        var body = new StackPanel { Spacing = 5 };
        body.Children.Add(new TextBlock { Text = value, FontSize = 21, FontWeight = FontWeight.SemiBold });
        body.Children.Add(new TextBlock { Text = label, FontSize = 10, Foreground = Brush.Parse(AgentstrapApp.IsLight ? "#536258" : "#83D09F") });
        return Card(body);
    }
    private static Button Button(string text, Action action, bool primary = false)
    {
        var button = new Button { Content = text, Classes = { "footer" } };
        if (primary) button.Classes.Add("primary");
        button.Click += (_, _) => action(); return button;
    }
    private static Button Button(string text, Func<Task> action, bool primary = false)
    {
        var button = Button(text, (Action)(() => { _ = action(); }), primary); return button;
    }
    private static StackPanel Row(params Control[] controls)
    {
        var row = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8 };
        foreach (var control in controls) row.Children.Add(control);
        return row;
    }
}
