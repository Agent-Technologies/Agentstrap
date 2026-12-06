#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
version="${VERSION:-0.1.0}"
appdir="$root/artifacts/appimage/Agentstrap-${version}-$(date +%Y%m%d-%H%M%S).AppDir"
mkdir -p "$appdir/usr/bin" "$appdir/usr/share/applications" "$appdir/usr/share/icons/hicolor/256x256/apps"
dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o "$appdir/usr/bin"
sed 's/^Name=.*/Name=Agentstrap Linux/; s/^Exec=.*/Exec=AppRun/' "$root/packaging/common/agentstrap.desktop" > "$appdir/com.agenttechnologies.Agentstrap.desktop"
cp "$appdir/com.agenttechnologies.Agentstrap.desktop" "$appdir/usr/share/applications/com.agenttechnologies.Agentstrap.desktop"
install -Dm644 "$root/assets/agentstrap.png" "$appdir/agentstrap.png"
install -Dm644 "$root/assets/agentstrap.png" "$appdir/agentstrap-linux.png"
cp "$appdir/agentstrap-linux.png" "$appdir/usr/share/icons/hicolor/256x256/apps/agentstrap-linux.png"
install -Dm644 "$root/packaging/appimage/agentstrap.appdata.xml" "$appdir/usr/share/metainfo/com.agenttechnologies.Agentstrap.appdata.xml"
cat > "$appdir/AppRun" <<'RUN'
#!/usr/bin/env sh
HERE="$(dirname "$(readlink -f "$0")")"
exec "$HERE/usr/bin/Agentstrap" "$@"
RUN
chmod +x "$appdir/AppRun" "$appdir/usr/bin/Agentstrap"
find "$appdir/usr/bin" -type f -name '*.so' -exec chmod a+x {} +
appimagetool="${APPIMAGETOOL:-$(command -v appimagetool || true)}"
if [[ -z "$appimagetool" ]]; then echo 'appimagetool is required to create the final AppImage (set APPIMAGETOOL to its path)' >&2; exit 2; fi
output="$root/artifacts/appimage/Agentstrap-Linux-${version}-x86_64.AppImage"
if [[ -e "$output" || -e "$output.sha256" ]]; then
  backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
  mkdir -p "$backup"
  for old in "$output" "$output.sha256"; do [[ ! -e "$old" ]] || cp -a "$old" "$backup/"; done
fi
"$appimagetool" "$appdir" "$output"
output_name="$(basename "$output")"
(cd "$(dirname "$output")" && sha256sum "$output_name" > "$output_name.sha256")
