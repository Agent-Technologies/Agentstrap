#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
version="${VERSION:-0.1.0}"
out="$root/artifacts/release"
publish="$out/publish-${version}-$(date +%Y%m%d-%H%M%S)"
mkdir -p "$out"
stage="$(mktemp -d "$out/.stage.XXXXXX")"
dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -p:Version="$version" -o "$publish"
install -Dm755 "$publish/Agentstrap" "$stage/Agentstrap"
# Avalonia's Skia renderer and text stack load these Linux native libraries
# at runtime. Keep them beside the single-file executable in the release tarball.
while IFS= read -r -d '' native_library; do
  install -Dm755 "$native_library" "$stage/$(basename "$native_library")"
done < <(find "$publish" -maxdepth 1 -type f \( -name '*.so' -o -name '*.so.*' \) -print0)
for required_library in libSkiaSharp.so libHarfBuzzSharp.so; do
  [[ -f "$stage/$required_library" ]] || {
    echo "Publish output is missing required Avalonia native library: $required_library" >&2
    exit 1
  }
done
install -Dm644 "$root/assets/agentstrap.png" "$stage/agentstrap.png"
install -Dm644 "$root/packaging/common/agentstrap.desktop" "$stage/agentstrap.desktop"
install -Dm644 "$root/LICENSE" "$stage/LICENSE"
archive="$out/agentstrap-linux-x86_64.tar.gz"
if [[ -e "$archive" ]]; then
  backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
  mkdir -p "$backup"
  cp -a "$archive" "$archive.sha256" "$backup/"
fi
tar --sort=name --mtime='UTC 2020-01-01' --owner=0 --group=0 --numeric-owner -czf "$archive" -C "$stage" .
archive_name="$(basename "$archive")"
(cd "$out" && sha256sum "$archive_name" > "$archive_name.sha256")
printf 'Built %s (%s)\n' "$archive" "$version"
