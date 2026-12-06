#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
out="$root/artifacts/arch"
mkdir -p "$out/source/publish"
if [[ "${SKIP_PUBLISH:-0}" != 1 ]]; then
  dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o "$out/source/publish"
fi
for required_library in libSkiaSharp.so libHarfBuzzSharp.so; do
  [[ -f "$out/source/publish/$required_library" ]] || {
    echo "Publish output is missing required Avalonia native library: $required_library" >&2
    exit 1
  }
done
cp "$root/packaging/common/agentstrap.desktop" "$out/source/agentstrap.desktop"
cp "$root/assets/agentstrap.png" "$out/source/agentstrap.png"
cp "$root/LICENSE" "$out/source/LICENSE"
cp "$root/packaging/arch/PKGBUILD" "$out/source/PKGBUILD"
cd "$out/source"
PKGDEST="$out" makepkg -f --nodeps
(cd "$out" && find . -maxdepth 1 -type f -name '*.pkg.tar.*' -exec sha256sum {} \; > SHA256SUMS)
