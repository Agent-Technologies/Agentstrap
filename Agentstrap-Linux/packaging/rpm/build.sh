#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
mkdir -p "$root/artifacts/rpm/BUILD" "$root/artifacts/rpm/BUILDROOT" "$root/artifacts/rpm/RPMS" "$root/artifacts/rpm/SOURCES" "$root/artifacts/rpm/SPECS" "$root/artifacts/rpm/SRPMS"
dotnet publish "$root/src/Agentstrap/Agentstrap.csproj" -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -o "$root/artifacts/rpm/SOURCES/publish/linux-x64"
cp "$root/packaging/common/agentstrap.desktop" "$root/artifacts/rpm/SOURCES/agentstrap.desktop"
cp "$root/assets/agentstrap.png" "$root/artifacts/rpm/SOURCES/agentstrap.png"
cp "$root/packaging/rpm/agentstrap.spec" "$root/artifacts/rpm/SPECS/agentstrap.spec"
rpmbuild --define "_topdir $root/artifacts/rpm" -bb "$root/artifacts/rpm/SPECS/agentstrap.spec"
shopt -s nullglob
for built_package in "$root"/artifacts/rpm/RPMS/*/*.rpm; do
  package="$root/artifacts/rpm/$(basename "$built_package")"
  if [[ -e "$package" ]]; then
    backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
    mkdir -p "$backup"
    cp -a "$package" "$backup/"
    [[ ! -e "$package.sha256" ]] || cp -a "$package.sha256" "$backup/"
  fi
  cp -a "$built_package" "$package"
  (cd "$root/artifacts/rpm" && sha256sum "$(basename "$package")" > "$(basename "$package").sha256")
done
rpm_packages=("$root"/artifacts/rpm/*.rpm)
if (("${#rpm_packages[@]}")); then
  checksum_file="$root/artifacts/rpm/SHA256SUMS"
  if [[ -e "$checksum_file" ]]; then
    backup="$root/.backups/release-artifacts/$(date +%Y%m%d-%H%M%S)"
    mkdir -p "$backup"
    cp -a "$checksum_file" "$backup/"
  fi
  (cd "$root/artifacts/rpm" && sha256sum *.rpm > SHA256SUMS)
fi
