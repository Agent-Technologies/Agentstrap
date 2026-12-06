#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
version="${VERSION:-0.1.0}"
arch="${DEB_ARCH:-amd64}"
out="$root/artifacts/deb"
stage="$out/agentstrap_${version}_${arch}"
dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o "$stage/usr/lib/agentstrap"
mkdir -p "$stage/usr/bin"
printf '#!/bin/sh\nexec /usr/lib/agentstrap/Agentstrap "$@"\n' > "$stage/usr/bin/agentstrap"
chmod 755 "$stage/usr/bin/agentstrap"
install -Dm644 "$root/assets/agentstrap.png" "$stage/usr/share/icons/hicolor/256x256/apps/agentstrap-linux.png"
install -Dm644 "$root/packaging/common/agentstrap.desktop" "$stage/usr/share/applications/agentstrap.desktop"
install -Dm644 "$root/LICENSE" "$stage/usr/share/doc/agentstrap/copyright"
mkdir -p "$stage/DEBIAN"
cat > "$stage/DEBIAN/control" <<CONTROL
Package: agentstrap
Version: $version
Section: games
Priority: optional
Architecture: $arch
Maintainer: Agent-Technologies
Description: Roblox experience and customization manager
Depends: libc6, libx11-6, libice6, libsm6, libfontconfig1, libfreetype6, libgl1
CONTROL
mkdir -p "$out"
package="$out/agentstrap_${version}_${arch}.deb"
if [[ -e "$package" ]]; then
  backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
  mkdir -p "$backup"
  cp -a "$package" "$backup/"
fi
if [[ -e "$package.sha256" || -e "$out/control.tar.gz" || -e "$out/data.tar.gz" || -e "$out/debian-binary" ]]; then
  backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
  mkdir -p "$backup"
  for old in "$package.sha256" "$out/control.tar.gz" "$out/data.tar.gz" "$out/debian-binary"; do [[ ! -e "$old" ]] || cp -a "$old" "$backup/"; done
fi
if command -v dpkg-deb >/dev/null 2>&1; then
  dpkg-deb --root-owner-group --build "$stage" "$package"
else
  command -v ar >/dev/null 2>&1 || { echo 'Install dpkg-deb or GNU ar to create a DEB package.' >&2; exit 2; }
  control="$out/.control-${version}-${arch}"
  data="$out/.data-${version}-${arch}"
  mkdir -p "$control" "$data"
  cp -a "$stage/DEBIAN/." "$control/"
  cp -a "$stage/." "$data/"
  tar -C "$control" -czf "$out/control.tar.gz" .
  tar -C "$data" --exclude=./DEBIAN -czf "$out/data.tar.gz" .
  printf '2.0\n' > "$out/debian-binary"
  (cd "$out" && ar rc "$package" debian-binary control.tar.gz data.tar.gz)
fi
package_name="$(basename "$package")"
(cd "$out" && sha256sum "$package_name" > "$package_name.sha256")
