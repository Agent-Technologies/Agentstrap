#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/../.." && pwd)"
: "${FLATPAK_REPO_URL:?Set FLATPAK_REPO_URL to the hosted signed OSTree repository URL}"
: "${FLATPAK_GPG_KEY_FILE:?Set FLATPAK_GPG_KEY_FILE to the public repository key file}"
version="${VERSION:-0.1.0}"
out="${1:-$root/artifacts/flatpak/Agentstrap-Linux-${version}-x86_64.flatpakref}"
[[ ! -e "$out" ]] || { echo "Refusing to overwrite existing file: $out" >&2; exit 1; }
key="$(base64 -w0 "$FLATPAK_GPG_KEY_FILE")"
mkdir -p "$(dirname "$out")"
cat > "$out" <<REF
[Flatpak Ref]
Version=1
Name=com.agenttechnologies.Agentstrap
Branch=stable
Title=Agentstrap Linux
Url=$FLATPAK_REPO_URL
IsRuntime=false
GPGKey=$key
REF
echo "Created $out. The repository must publish the app and runtime metadata before this reference can install it."
