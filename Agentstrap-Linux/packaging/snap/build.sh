#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
version="${VERSION:-0.1.0}"
out="$root/artifacts/snap"
timestamp="$(date +%Y%m%d-%H%M%S)"
stage="$out/stage-${version}-$timestamp"
publish="${PUBLISH_DIR:-}"
if [[ "${SKIP_PUBLISH:-0}" != 1 ]]; then
  publish="$out/publish-${version}-$timestamp"
  dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -p:Version="$version" -o "$publish"
fi
[[ -x "$publish/Agentstrap" ]] || { echo "Publish output missing Agentstrap: $publish" >&2; exit 1; }
for required_library in libSkiaSharp.so libHarfBuzzSharp.so; do
  [[ -f "$publish/$required_library" ]] || { echo "Publish output missing required Avalonia native library: $required_library" >&2; exit 1; }
done
command -v snap >/dev/null 2>&1 || { echo 'The snapd snap pack command is required to build the Snap.' >&2; exit 2; }
snapdir="$stage/snap-root"
packed_dir="$stage/packed"
mkdir -p "$snapdir/bin" "$snapdir/meta/gui" "$packed_dir"
install -Dm755 "$publish/Agentstrap" "$snapdir/bin/Agentstrap"
install -Dm755 "$publish/libSkiaSharp.so" "$snapdir/bin/libSkiaSharp.so"
install -Dm755 "$publish/libHarfBuzzSharp.so" "$snapdir/bin/libHarfBuzzSharp.so"
install -Dm644 "$root/assets/agentstrap.png" "$snapdir/meta/gui/agentstrap-linux.png"
sed 's/^Name=.*/Name=Agentstrap Linux/; s/^Exec=.*/Exec=agentstrap-linux/; s|^Icon=.*|Icon=${SNAP}/meta/gui/agentstrap-linux.png|' "$root/packaging/common/agentstrap.desktop" > "$snapdir/meta/gui/agentstrap.desktop"
sed "s/@VERSION@/$version/" "$root/packaging/snap/snap.yaml.in" > "$snapdir/meta/snap.yaml"
snap pack "$snapdir" "$packed_dir"
package="$out/agentstrap-linux_${version}_amd64.snap"
generated="$packed_dir/$(basename "$package")"
[[ -f "$generated" ]] || { echo "Snap pack did not create the expected file: $generated" >&2; exit 1; }
if [[ -e "$package" ]]; then
  backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
  mkdir -p "$backup"
  cp -a "$package" "$backup/"
  [[ ! -e "$package.sha256" ]] || cp -a "$package.sha256" "$backup/"
fi
install -Dm644 "$generated" "$package"
(cd "$out" && sha256sum "$(basename "$package")" > "$(basename "$package").sha256")
