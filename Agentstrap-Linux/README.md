# Agentstrap Linux Edition

Agentstrap Linux is an independent Avalonia desktop implementation inspired by the existing Windows Agentstrap project. It uses the original Agentstrap name, icon artwork, and Rubik typography while keeping its solution and runtime data separate from the Windows project.

## Compatibility

Targets 64-bit Linux desktops including Arch Linux, EndeavourOS, CachyOS, Fedora, Bazzite, Ubuntu, and Debian. The UI is built with Avalonia and supports KDE Plasma and GNOME through Avalonia's Linux desktop backend and XDG conventions.

**Roblox compatibility is community-runtime based.** Player launches are handed to the Sober Flatpak (`org.vinegarhq.Sober`); Studio launches are handed to the Vinegar Flatpak (`org.vinegarhq.Vinegar`). Both runtimes must be installed separately. Agentstrap checks for the Flatpaks, but that only confirms the runtime exists; Sober may still need its own first-run Roblox setup. Sober does not reuse a Windows Roblox install managed by Agentstrap. Finish any requested setup inside Sober. Agentstrap does not install software. These projects are independent of Roblox and may change or stop working as Roblox changes.

## Current features

- Local experience records with favorites, place ID parsing, and links to Roblox web pages.
- Local launch analytics and notification history, plus saved auto-join behavior and optional launch confirmation.
- Local profiles for settings and experience records, JSON backup export, basic runtime diagnostics, and XDG desktop shortcut creation.
- Game roulette based on the saved local library and local history.
- A lightweight Sidequest prompt generator.
- Sober Player and Vinegar Studio launch routing through Flatpak, with installed-runtime detection.
- Mod file workspace and JSON fast-flag draft editor.
- A grouped, collapsible sidebar based on Windows navigation, rounder graphite surfaces, dark and light themes, and Fluent Avalonia controls.

Analytics are based on Agentstrap's own launch records; Sober and Vinegar do not provide session duration to Agentstrap. Features that write Roblox client files, launch overlays, or depend on Windows APIs are not represented as complete. See `AGENTS.MD` for the feature-by-feature status.

## Install on Linux

The user-level curl installer is:

```sh
curl -fsSL https://agentstrap-linux.pages.dev/install | bash
```

It selects the published Linux release archive, verifies its SHA-256, checks that the Avalonia native libraries are present, and installs into `~/.local/share/agentstrap`. The corrected archive is built at `artifacts/release/agentstrap-linux-x86_64.tar.gz`; publish that archive and its checksum sidecar to the GitHub release before directing other users to install. To open the app after installation, use the optional flag:

```sh
curl -fsSL https://agentstrap-linux.pages.dev/install | bash -s -- --launch
```

You can also install a local archive with `install.sh --archive <file> --version V0.1.0`. The Windows edition remains the existing GitHub `.exe` download and is not changed by the Linux installer.

Windows download: [Agentstrap.exe from the latest GitHub release](https://github.com/Agent-Technologies/Agentstrap/releases/latest/download/Agentstrap.exe).

Package build scripts live in `packaging/`: `deb/build.sh`, `rpm/build.sh`, `arch/build.sh`, `appimage/build.sh`, `flatpak/build.sh`, and `snap/build.sh`. The Homebrew formula is in `homebrew/agentstrap-linux.rb`. Package manager installs do not open GUI applications automatically; the curl installer has an opt-in `--launch` flag.

Built x86_64 packages are kept in their matching folders: `artifacts/deb/agentstrap_0.1.0_amd64.deb`, `artifacts/appimage/Agentstrap-Linux-0.1.0-x86_64.AppImage`, `artifacts/rpm/agentstrap-0.1.0-1.fc45.x86_64.rpm`, `artifacts/arch/agentstrap-0.1.0-1-x86_64.pkg.tar.zst`, `artifacts/flatpak/Agentstrap-Linux-0.1.0-x86_64.flatpak`, and `artifacts/snap/agentstrap-linux_0.1.0_amd64.snap`. The curl/Homebrew archive is `artifacts/release/agentstrap-linux-x86_64.tar.gz`. Checksum files are beside each package. The RPM, Arch, Flatpak, and Snap packages were built locally; they have not been installed on each target distribution.

The Homebrew formula is prepared, but `brew install Agent-Technologies/agentstrap/agentstrap-linux` will work only after it is placed in a published Homebrew tap. Homebrew installs named formulae from taps; this source tree keeps all Linux development under `Agentstrap-Linux`, so it does not add a formula at the Windows repository root.

A `.flatpak` bundle is a downloadable app bundle. A `.flatpakref` points to a hosted, signed Flatpak repository used for installation and updates, so it can only be generated after that repository is published. See `packaging/flatpak/README.md`.

The corrected local builds have not been uploaded to the GitHub release or deployed to Cloudflare Pages. A `.flatpakref` still requires a hosted signed OSTree repository; see `packaging/flatpak/README.md`. For a local framework-dependent development run, install the .NET 10 SDK and run:

```sh
dotnet run --project src/Agentstrap/Agentstrap.csproj
```

The application stores settings under `$XDG_CONFIG_HOME/agentstrap` (or `~/.config/agentstrap`) and creates `mods/` and `extensions/` workspaces under `$XDG_DATA_HOME/agentstrap` (or `~/.local/share/agentstrap`).

## Build

```sh
dotnet restore Agentstrap-Linux.sln
dotnet build Agentstrap-Linux.sln -c Release
packaging/release/build.sh
```

The Linux edition reports `V0.1.0 · Pre-Alpha`; this version change applies only to `Agentstrap-Linux`. A self-contained publish bundles the .NET runtime. Distribution packages still need validation on their target systems before public release.
