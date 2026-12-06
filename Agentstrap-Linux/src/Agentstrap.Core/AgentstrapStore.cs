using System.Text.Json;
using System.Text.Json.Serialization;

namespace Agentstrap.Core;

public sealed class ExperienceRecord
{
    public string PlaceId { get; set; } = "";
    public string Name { get; set; } = "";
    public DateTime AddedUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LastLaunchedUtc { get; set; }
    public int LaunchCount { get; set; }
    public bool Favorite { get; set; }
    public string Notes { get; set; } = "";
}

public sealed class AgentstrapSettings
{
    public string Theme { get; set; } = "Dark";
    public string RobloxExecutable { get; set; } = "";
    public string Runner { get; set; } = "";
    public string LaunchArguments { get; set; } = "";
    public List<string> RouletteHistory { get; set; } = [];
    public string AutoJoinPlaceId { get; set; } = "";
    public bool ConfirmLaunch { get; set; }
    public bool StartMinimized { get; set; }
    public bool CheckUpdatesOnStartup { get; set; } = true;
}

public sealed class LocalNotification
{
    public string Message { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string Kind { get; set; } = "Info";
}

/// <summary>Local JSON-backed settings and experience library under XDG_CONFIG_HOME.</summary>
public sealed class AgentstrapStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } };
    public string DataDirectory { get; }
    public string UserDataDirectory { get; }
    private string SettingsPath => Path.Combine(DataDirectory, "settings.json");
    private string RecordsPath => Path.Combine(DataDirectory, "experiences.json");
    private string NotificationsPath => Path.Combine(DataDirectory, "notifications.json");

    public AgentstrapStore(string? dataDirectory = null)
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var configHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        DataDirectory = dataDirectory ?? Path.Combine(string.IsNullOrWhiteSpace(configHome) ? Path.Combine(home, ".config") : configHome, "agentstrap");
        var xdgData = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
        UserDataDirectory = dataDirectory is not null ? dataDirectory : Path.Combine(string.IsNullOrWhiteSpace(xdgData) ? Path.Combine(home, ".local", "share") : xdgData, "agentstrap");
        Directory.CreateDirectory(DataDirectory); Directory.CreateDirectory(UserDataDirectory);
    }

    public AgentstrapSettings LoadSettings() => Read(SettingsPath, new AgentstrapSettings());
    public void SaveSettings(AgentstrapSettings settings) => Write(SettingsPath, settings);
    public List<ExperienceRecord> LoadExperiences() => Read(RecordsPath, new List<ExperienceRecord>());
    public void SaveExperiences(List<ExperienceRecord> records) => Write(RecordsPath, records);
    public List<LocalNotification> LoadNotifications() => Read(NotificationsPath, new List<LocalNotification>());
    public void SaveNotifications(List<LocalNotification> notifications) => Write(NotificationsPath, notifications);
    public string ProfilesDirectory => Ensure("profiles");
    public string ModsDirectory => EnsureData("mods");
    public string ExtensionsDirectory => EnsureData("extensions");
    public string FlagsPath => Path.Combine(DataDirectory, "fastflags.json");
    public string Ensure(string child) { var p = Path.Combine(DataDirectory, child); Directory.CreateDirectory(p); return p; }
    public string EnsureData(string child) { var p = Path.Combine(UserDataDirectory, child); Directory.CreateDirectory(p); return p; }
    public static bool TryGetPlaceId(string input, out string id)
    {
        var match = System.Text.RegularExpressions.Regex.Match(input ?? "", @"(?:placeId=)?(\d{1,20})", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        id = match.Success ? match.Groups[1].Value : ""; return match.Success;
    }
    private static T Read<T>(string path, T fallback) { try { return File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions) ?? fallback : fallback; } catch { return fallback; } }
    private static void Write<T>(string path, T value) { var tmp = path + ".tmp"; File.WriteAllText(tmp, JsonSerializer.Serialize(value, JsonOptions)); File.Move(tmp, path, true); }
}
