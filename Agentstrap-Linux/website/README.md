# Agentstrap Linux site · Cloudflare Pages

This is a static Cloudflare Pages upload folder. It has no build step or server-side code. Keep the Pages project name `agentstrap-linux` to use the command shown on the page; otherwise update `index.html` to match the assigned `*.pages.dev` host.

## Deploy

Create a Pages project with Direct Upload and upload the contents of this folder, or from the repository root run:

```sh
npx wrangler pages deploy Agentstrap-Linux/website --project-name=agentstrap-linux
```

Cloudflare Pages supports uploading a folder of prebuilt static assets; `_redirects` and `_headers` are read from that asset directory. See [Direct Upload](https://developers.cloudflare.com/pages/get-started/direct-upload/), [redirects](https://developers.cloudflare.com/pages/configuration/redirects/), and [headers](https://developers.cloudflare.com/pages/configuration/headers/).

## Install URL

The short install command is:

```sh
curl -fsSL https://agentstrap-linux.pages.dev/install | bash
```

`/install` redirects to `install.sh`, which contains the complete user-level installer. It downloads the Linux release archive, verifies its SHA-256, and refuses archives missing Avalonia's Skia and HarfBuzz libraries. Before announcing a corrected install, replace the Linux tarball on the GitHub release and upload its `.sha256` sidecar, then deploy the contents of this `website/` directory to Cloudflare Pages.

If you rename the Pages project, change `agentstrap-linux.pages.dev` in `index.html` and in this README. If you use a custom domain, replace it with that domain.

The existing Windows `.exe` remains linked to the latest GitHub release. This site does not modify or host the Windows application.
