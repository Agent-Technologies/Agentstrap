# Agentstrap Linux Developer Notes

## Scope and reference inspection

This tree is a standalone Linux port. The Windows project at the parent directory is the read-only source reference. The Windows application is a .NET 10 WPF/WinForms hybrid with a large MVVM and service codebase. Its navigation includes Dashboard, Game Roulette, Experience Records, analytics, Sidequest, extensions, mods, fast flags, profiles, launch/configuration pages, and diagnostics. It uses JSON managers for settings and fast flags, Roblox deployment APIs for client versions, a Windows registry for installation discovery, and Windows process/shortcut/UI APIs. The Windows extension validator explicitly requires `Windows`, the overlay assets target `RobloxPlayerBeta.exe`, and rendering integrations include Direct3D/Vortice.

The Linux edition deliberately uses independent code and configuration. No Windows source file is linked into this solution.

## Architecture

- `src/Agentstrap.Core`: cross-platform models and JSON-backed local settings/experience store under XDG config/data homes.
- `src/Agentstrap.Platform`: `IDesktopPlatform` boundary and Linux implementation for XDG paths, Flatpak runtime detection, URI opening, and Sober/Vinegar process launch.
- `src/Agentstrap.UI`: Avalonia application and navigation/screens.
- `src/Agentstrap`: executable entry point and Linux publish target.
- `assets`: copied Agentstrap icon and font assets.
- `packaging`: AppImage, DEB, RPM, and Arch package starting points.

UI screens call Core services for local state and Platform via `IDesktopPlatform` for OS actions. Extend the platform interface rather than adding OS-specific calls to Core or view code.

## Stack and dependencies

- .NET 10, C# nullable reference types, System.Text.Json, HttpClient, System.IO, and System.Diagnostics.Process.
- Avalonia 11, Avalonia Fluent theme and desktop backend.
- CommunityToolkit.Mvvm, Markdig, SharpZipLib, and AvaloniaEdit are included in the Core/UI project references for future parity work. Current initial screens are primarily Avalonia controls and do not yet use every listed dependency.

## Development and build

Requires .NET 10 SDK and network access for NuGet restore.

```sh
dotnet restore Agentstrap-Linux.sln
dotnet build Agentstrap-Linux.sln -c Release
dotnet run --project src/Agentstrap/Agentstrap.csproj
dotnet publish src/Agentstrap/Agentstrap.csproj -c Release -r linux-x64 --self-contained true -o publish/linux-x64
```

Linux user state defaults to `~/.config/agentstrap`, respecting `XDG_CONFIG_HOME` through the platform environment. The experience list and settings are separate JSON files under XDG config; mod and extension workspaces are under XDG data. Fast-flag drafts are stored separately. Do not put credentials or Roblox cookies in this store.

## Feature parity and status

| Windows feature | Linux status | Notes |
|---|---|---|
| Branding, navigation, dashboard | Partial | Original icon and Rubik font copied; desktop shell with a collapsible Windows-style navigation, persisted dark/light themes, rounded graphite surfaces, and the Agentstrap icon/Rubik type. Animation polish and full original page parity remain. |
| Install/version update | Partial | Sober and Vinegar are detected and launched through Flatpak; Agentstrap does not install or update those runtimes. |
| Roblox client detection | Partial | Detects Sober and Vinegar Flatpak IDs only. Runtime presence does not confirm Roblox/Studio setup inside the Flatpak. Sober maintains a separate runtime from Windows Agentstrap installs. |
| Roblox launching/custom arguments | Partial/usable | Player routes through Sober with optional saved auto-join place; Studio routes through Vinegar `studio run`. Optional confirmation is supported. Arbitrary Windows arguments and auth launch flows are not ported. |
| Mods | Partial | Creates a local workspace only; no injection/copy into Roblox client. |
| Fast flags | Partial | Valid JSON draft persistence; no validation against current Roblox allowlist or automatic client application. Vulkan key is only a draft; renderer behavior cannot be guaranteed. |
| Modrinth | Not found in inspected Windows source | No Modrinth endpoint/feature found in searched source. |
| Game Roulette | Partial/usable | Selects from saved records and stores local roll history. Launch sends the selected place URI to Sober. |
| Experience records | Partial/usable | Add by URL/place ID, save locally, favorite, open public game page, and launch through Sober. No session-duration telemetry. |
| Sidequest | Partial/usable | Local prompt generator; not tied to Roblox session telemetry. |
| Extensions | Unsupported | Windows package schema and asset overlays target the Windows client. UI documents status; no Linux package activation. |
| Profiles/backups | Partial/usable | Save/apply local settings and experience record snapshots. Advanced page exports a JSON backup. Windows profile schema/diffs and Fast Flag/mod inclusion are not ported. |
| Vulkan / Direct3D | Unsupported | Windows code uses Vortice/DXGI/D3D11. Linux Vulkan controls would need to be verified with a supported Roblox runtime. |
| Records / analytics | Partial/usable | Analytics reports saved record launch counts and recent launches. Sober/Vinegar do not expose session duration to Agentstrap. |
| Notifications | Partial/usable | Local launch events and errors persist in a bounded notification history. Runtime connection and server notifications are unsupported. |
| Integrations | Partial | Auto-join place can be saved. Windows overlays, Discord presence, activity/server tracking, and credential-based services are unavailable. |
| Behaviour and QoL | Partial/usable | Launch confirmation, auto-join, theme, and local preferences persist. Windows client reinstall/update controls and automatic startup behavior are not implemented. |
| XDG desktop/autostart | Partial | Can create a user desktop launcher; package templates install application entries. The app does not enable autostart by default. |
| Diagnostics | Partial/usable | Checks writable config storage, desktop session, and Sober/Vinegar Flatpak presence. Does not inspect runtime internals. |
| Updates/deployment | Informational | Shows Linux Pre-Alpha v0.1.0 and runtime status. No app update feed or Roblox deployment channel controls are configured. |

A visible UI page or stored draft must not be described as a completed client integration. Local feature data stays under XDG config; never store credentials or Roblox cookies.

## Packaging

The Linux version is `0.1.0`, displayed as `V0.1.0 · Pre-Alpha`; this does not alter Windows versioning. `packaging/release/build.sh` creates the common x86_64 self-contained tarball and SHA-256 sidecar, including the Avalonia Skia and HarfBuzz native libraries. The installer checks for both libraries before changing the current installation. DEB, AppImage, RPM, Arch, Flatpak, and Snap package files are built in their matching `artifacts/<format>/` directories, with checksums alongside them. The RPM, Arch, Flatpak, and Snap packages were built with tools in isolated Fedora, Arch, and Ubuntu containers; package installation was not tested on each target distribution. The Homebrew formula is prepared for the Linux release archive. A `.flatpakref` additionally requires a hosted signed OSTree repository. Package-manager installs do not auto-launch the GUI; the curl script has opt-in `--launch`.

## Known limitations

- Roblox, Sober, and Vinegar compatibility can change independently of Agentstrap. Runtime detection checks installed Flatpak application IDs, not whether Roblox has finished first-run setup, login, or gameplay.
- Player and Studio launch commands are wired but still need a real game/session test on a machine with the runtimes installed.
- Distribution package installation still needs validation on each target family.
- The public V0.1.0 Linux release archive was missing Avalonia's native Skia and HarfBuzz libraries. The corrected archive is built locally; update the GitHub release archive and checksum before new users install.
- There is no automated test project yet. The Linux UI was started in a graphical session. Player/Studio launch buttons were not used during UI verification.
