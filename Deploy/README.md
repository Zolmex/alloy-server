# Deploy tool

A menu-driven tool to deploy and update the servers, and to package and publish the client. It is one PowerShell
script, so it runs everywhere PowerShell does:

```pwsh
# Windows (PowerShell 5.1 or 7)
.\Deploy\Deploy.ps1

# Linux / macOS, needs PowerShell 7: https://learn.microsoft.com/powershell/scripting/install/installing-powershell
pwsh ./Deploy/Deploy.ps1

# Print the status and the checks, then exit, no menu
pwsh ./Deploy/Deploy.ps1 -ChecksOnly
```

If Windows refuses to run it: `powershell -ExecutionPolicy Bypass -File .\Deploy\Deploy.ps1`.
Navigation is number + Enter; `0` or `q` goes back, `?` shows the help. Set `NO_COLOR` to run without colors.

## What it does

| Option | What happens | Needs |
|--------|--------------|-------|
| Status and checks | Versions of both repositories, git state, Docker and the tools, and what is missing, with an offer to install the missing tools | nothing |
| First-time server setup | The steps to do on the VPS (Docker, firewall), then it clones the client if missing, asks which address players connect to, builds and starts everything | Docker |
| Update the server | Pulls both repositories, rebuilds the images, backs up the database, restarts. With checks and a pause on failure | Docker |
| Package the client | Builds the client for Windows, Linux or both, and zips the output into `client-packages/`. The version in the file name matches the build, from `VERSION.txt` plus the commit count | .NET SDK (Wine on Linux) |
| Publish a client release | Uploads the zips and a `latest.json` manifest to a GitHub release of the client repository, with `gh`. The tag is `v<version>` | gh, signed in |
| Server operations | Restart, rebuild without pulling, logs, make/remove an admin, back up the database into `backups/`, set the server address | Docker |

## Where it runs

The server options (setup, update, operations) need Docker and the compose files, so they run on the machine hosting
the servers, usually the VPS. The client options (package, publish) need the .NET SDK and, for publishing, the
GitHub CLI logged in with an account that can create releases in the client repository.

The tool finds everything relative to itself: the server repository is where it lives, the client repository is
expected next to it (`../AlloyClient`), like the build and the Docker setup require.

## Notes

- `client-packages/` and `backups/` are git-ignored; the zips and the database copies are too big for the repository.
- `latest.json` lists the version, the download URLs and the SHA-256 of each package. The client does not use it yet,
  it is there for when updates are added back.
- Packaging builds with `dotnet build -c Release -r <rid> -p:SolutionDir=...`, the same command the content pipeline
  needs. On Linux that step needs Wine, like building the client normally does.
- The update flow: build before stopping, database backup before the restart, `--wait`
  on startup, and the logs are shown if something does not come up.
- Setting the server address writes `GAME_SERVER_ADDRESS` to `.env`, which Docker reads when
  it creates the containers — that address wins over the `<Address>` in `gameServerConfig.xml`,
  which is what development uses. `.env` is not part of the repository, so git stays clean.
- Missing a tool? The status screen and the actions that need it offer to install docker,
  the .NET SDK and the gh CLI with their official installers, after a confirmation. An SDK
  from an earlier run is reused instead of installed again, even when it was installed by
  another user and you run as root. On Linux the docker install needs root; gh installs
  system-wide as root, or per-user into ~/.local/bin without it; after installing docker
  your user may need to log out and back in to use it without sudo.
