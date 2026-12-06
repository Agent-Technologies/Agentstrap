#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
version="${VERSION:-0.1.0}"
app_id="com.agenttechnologies.Agentstrap"
out="$root/artifacts/flatpak"
source="$out/source"
repo="$out/repo"
build="$out/build"

command -v flatpak-builder >/dev/null 2>&1 || { echo 'flatpak-builder is required to build the Flatpak.' >&2; exit 2; }
mkdir -p "$source"
dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -p:Version="$version" -o "$source"
install -Dm644 "$root/assets/agentstrap.png" "$source/agentstrap.png"
sed 's/^Name=.*/Name=Agentstrap Linux/; s/^Exec=.*/Exec=Agentstrap/; s/^Icon=.*/Icon=com.agenttechnologies.Agentstrap/' "$root/packaging/common/agentstrap.desktop" > "$source/agentstrap.desktop"
flatpak-builder --force-clean --disable-rofiles-fuse --default-branch=stable --user --install-deps-from=flathub --repo="$repo" "$build" "$root/packaging/flatpak/com.agenttechnologies.Agentstrap.yml"
bundle="Agentstrap-Linux-${version}-x86_64.flatpak"
flatpak build-bundle "$repo" "$out/$bundle" "$app_id" stable --runtime-repo=https://dl.flathub.org/repo/flathub.flatpakrepo
(cd "$out" && sha256sum "$bundle" > "$bundle.sha256")
