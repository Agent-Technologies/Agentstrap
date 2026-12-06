using System.ComponentModel;
using System.Diagnostics;

namespace Agentstrap.Platform;

public interface IDesktopPlatform
{
    string ConfigHome { get; }
    Task<bool> IsFlatpakAppInstalledAsync(string appId, CancellationToken cancellationToken = default);
    Task<Process?> LaunchRobloxPlayerAsync(string? placeId = null, CancellationToken cancellationToken = default);
    Task<Process?> LaunchRobloxStudioAsync(CancellationToken cancellationToken = default);
    Task OpenUriAsync(string uri, CancellationToken cancellationToken = default);
}

/// <summary>Linux desktop integrations. Roblox Player is delegated to Sober and Studio to Vinegar.</summary>
public sealed class LinuxPlatform : IDesktopPlatform
{
    public const string SoberAppId = "org.vinegarhq.Sober";
    public const string VinegarAppId = "org.vinegarhq.Vinegar";
    public string ConfigHome => Environment.GetEnvironmentVariable("XDG_CONFIG_HOME") is { Length: > 0 } xdg ? xdg : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");

    public async Task<bool> IsFlatpakAppInstalledAsync(string appId, CancellationToken cancellationToken = default)
    {
        try
        {
            var start = HostCommand("flatpak", "info", appId);
            start.RedirectStandardError = true; start.RedirectStandardOutput = true;
            using var process = Process.Start(start);
            if (process is null) return false;
            await process.WaitForExitAsync(cancellationToken);
            return process.ExitCode == 0;
        }
        catch (Win32Exception) { return false; }
    }

    public async Task<Process?> LaunchRobloxPlayerAsync(string? placeId = null, CancellationToken cancellationToken = default)
    {
        await EnsureInstalled(SoberAppId, "Sober", cancellationToken);
        var start = HostCommand("flatpak", "run", SoberAppId);
        if (!string.IsNullOrWhiteSpace(placeId))
            start.ArgumentList.Add($"roblox://experiences/start?placeId={Uri.EscapeDataString(placeId)}");
        return Process.Start(start);
    }

    public async Task<Process?> LaunchRobloxStudioAsync(CancellationToken cancellationToken = default)
    {
        await EnsureInstalled(VinegarAppId, "Vinegar", cancellationToken);
        var start = HostCommand("flatpak", "run", VinegarAppId, "studio", "run");
        return Process.Start(start);
    }

    public async Task OpenUriAsync(string uri, CancellationToken cancellationToken = default)
    {
        var p = Process.Start(HostCommand("xdg-open", uri));
        if (p is not null) await p.WaitForExitAsync(cancellationToken);
    }

    private static ProcessStartInfo HostCommand(string command, params string[] arguments)
    {
        var inFlatpak = !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FLATPAK_ID"));
        var start = new ProcessStartInfo(inFlatpak ? "flatpak-spawn" : command) { UseShellExecute = false };
        if (inFlatpak) { start.ArgumentList.Add("--host"); start.ArgumentList.Add(command); }
        foreach (var argument in arguments) start.ArgumentList.Add(argument);
        return start;
    }

    private static async Task EnsureInstalled(string appId, string name, CancellationToken cancellationToken)
    {
        try
        {
            var start = HostCommand("flatpak", "info", appId); start.RedirectStandardError = true; start.RedirectStandardOutput = true;
            using var check = Process.Start(start);
            if (check is null) throw new InvalidOperationException("Could not start Flatpak.");
            await check.WaitForExitAsync(cancellationToken);
            if (check.ExitCode != 0) throw new InvalidOperationException($"{name} is not installed. Install it from Flathub (Flatpak ID: {appId}), then try again.");
        }
        catch (Win32Exception ex) { throw new InvalidOperationException("Flatpak was not found. Install Flatpak and the Sober/Vinegar runtimes to launch Roblox.", ex); }
    }
}
