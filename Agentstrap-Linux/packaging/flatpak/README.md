# Flatpak distribution

`build.sh` creates a directly installable `.flatpak` bundle, which includes the application but downloads the Flatpak runtime separately. A `.flatpakref` is different: it points to a hosted OSTree repository and must contain that repository's public signing key. Generate it only after a signed repository is hosted:

```sh
FLATPAK_REPO_URL=https://example.invalid/repo \
FLATPAK_GPG_KEY_FILE=repo-public.gpg \
./create-flatpakref.sh
```

The application asks Flatpak to launch host-installed Sober and Vinegar through `flatpak-spawn`; the manifest grants the Flatpak host-command permission for that purpose.
