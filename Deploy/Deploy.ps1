#requires -Version 5.1
<#
.SYNOPSIS
    The Alloy deploy tool: a menu-driven TUI to deploy and update the servers,
    and to package and publish the client.

.DESCRIPTION
    Run it with no arguments for the menu. Everything else is in Deploy/README.md.

    Server operations (setup, update, restart, logs, backups) need Docker and
    run on the machine hosting the servers, usually the VPS. Client packaging
    needs the .NET SDK and the AlloyClient repository next to this one.

.EXAMPLE
    pwsh ./Deploy/Deploy.ps1

.EXAMPLE
    pwsh ./Deploy/Deploy.ps1 -ChecksOnly
#>
param(
    # Print the status and the checks, then exit, without the menu
    [switch]$ChecksOnly
)

$ErrorActionPreference = 'Continue' # native commands: we check $LASTEXITCODE ourselves
$script:UseColor = -not $env:NO_COLOR # the NO_COLOR convention: any non-empty value disables color

if (-not $PSScriptRoot) {
    Write-Host 'Run this script as a file, like: pwsh ./Deploy/Deploy.ps1'
    exit 1
}

# ---------------------------------------------------------------- paths ----

$ServerRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$ClientRootExpected = Join-Path (Split-Path $ServerRoot -Parent) 'AlloyClient'
$ClientRoot = $null
if (Test-Path (Join-Path $ClientRootExpected '.git')) { $ClientRoot = $ClientRootExpected }
$ComposeFile = Join-Path $ServerRoot 'compose.yaml'
$GameServerConfig = Join-Path $ServerRoot 'Common/Resources/Config/Data/gameServerConfig.xml'
$EnvFile = Join-Path $ServerRoot '.env'
$PackagesDir = Join-Path $ServerRoot 'client-packages'
$BackupsDir = Join-Path $ServerRoot 'backups'
$ClientRepoUrl = 'https://github.com/NotTheLegend/AlloyClient.git'

# ------------------------------------------------------------- console ----

function Write-Line([string]$Text, [string]$Color) {
    if ($script:UseColor) { Write-Host $Text -ForegroundColor $Color }
    else { Write-Host $Text }
}

function Write-Headline([string]$Text) {
    Write-Host ''
    Write-Line "  $Text" 'Cyan'
    Write-Line ('  ' + ('-' * [Math]::Max($Text.Length, 30))) 'DarkGray'
    Write-Host ''
}

function Write-Ok([string]$Text) { Write-Line "  [ ok ] $Text" 'Green' }
function Write-Warn([string]$Text) { Write-Line "  [warn] $Text" 'Yellow' }
function Write-Bad([string]$Text) { Write-Line "  [fail] $Text" 'Red' }
function Write-Info([string]$Text) { Write-Line "  $Text" 'Gray' }

function Clear-Screen {
    if (-not [Console]::IsOutputRedirected) { Clear-Host }
}

function Pause-Back {
    Read-Host "`n  Press Enter to continue" | Out-Null
}

function Confirm {
    param([string]$Question)
    $answer = Read-Host "  $Question (y/N)"
    return $answer -match '^(y|yes)$'
}

function Show-Menu {
    param([string]$Title, [string[]]$Options)
    Clear-Screen
    Write-Host ''
    Write-Line "  $Title" 'Cyan'
    Write-Line ('  ' + ('=' * [Math]::Max($Title.Length, 30))) 'DarkGray'
    Write-Host ''
    for ($i = 0; $i -lt $Options.Count; $i++) {
        Write-Host ('    {0}. {1}' -f ($i + 1), $Options[$i])
    }
    Write-Host ''
    Write-Line '    0. Back' 'DarkGray'
    Write-Line '    ?. Help' 'DarkGray'
    Write-Host ''
}

function Read-Choice {
    param([int]$Max, [switch]$Help)
    while ($true) {
        $raw = (Read-Host '  Choice').Trim().ToLowerInvariant()
        if ($Help -and $raw -eq '?') { return '?' }
        if ($raw -in @('0', 'q', 'b', 'back')) { return 0 }
        $number = 0
        if ([int]::TryParse($raw, [ref]$number) -and $number -ge 1 -and $number -le $Max) { return $number }
        if ($Help) { Write-Warn 'Enter a number from the menu, 0 to go back, or ? for help.' }
        else { Write-Warn 'Enter a number from the menu, or 0 to go back.' }
    }
}

function Show-Help {
    Clear-Screen
    Write-Headline 'Help'
    Write-Info 'Keys: number to choose, 0 or q to go back, ? for this help.'
    Write-Info 'Confirmations ask before anything stops or uploads. Ctrl+C aborts.'
    Write-Host ''
    Write-Info '1. Status      versions, git, docker and tools. Needs nothing.'
    Write-Info '2. Setup       first deploy on the VPS. Needs Docker.'
    Write-Info '3. Update      pull, rebuild and restart. Needs Docker.'
    Write-Info '4. Package     build the client zips. Needs the .NET SDK (Wine on Linux).'
    Write-Info '5. Publish     upload to a GitHub release. Needs gh, signed in.'
    Write-Info '6. Server ops  restart, logs, admin, backups, server address. Needs Docker.'
    Pause-Back
}

function Invoke-Flow {
    param([string]$Name, [scriptblock]$Flow)
    try {
        & $Flow
    } catch {
        Write-Host ''
        Write-Bad "$Name failed: $($_.Exception.Message)"
    }
    Pause-Back
}

# ----------------------------------------------------------------- git ----

function Get-GitInfo {
    param([string]$Path)
    $info = [pscustomobject]@{
        Exists = Test-Path (Join-Path $Path '.git')
        Branch = $null
        Dirty  = $false
        Ahead  = $null
        Behind = $null
    }
    if (-not $info.Exists) { return $info }

    Push-Location $Path
    try {
        $info.Branch = git rev-parse --abbrev-ref HEAD 2>$null
        $info.Dirty = [bool](git status --porcelain 2>$null)
        $upstream = git rev-parse --abbrev-ref '@{u}' 2>$null
        if ($LASTEXITCODE -eq 0 -and $upstream) {
            $counts = git rev-list --count --left-right "$upstream...HEAD" 2>$null
            if ($LASTEXITCODE -eq 0 -and $counts) {
                $parts = "$counts" -split '\s+'
                $info.Behind = [int]$parts[0] # commits only in the upstream
                $info.Ahead = [int]$parts[1]  # commits only in HEAD
            }
        }
    } finally {
        Pop-Location
    }
    return $info
}

function Get-ProjectVersion {
    param([string]$RepoPath)
    # Mirrors Version.targets: VERSION.txt has MAJOR.MINOR, PATCH counts the
    # commits since that file last changed
    $versionFile = Join-Path $RepoPath 'VERSION.txt'
    if (-not (Test-Path $versionFile)) { return $null }
    $majorMinor = (Get-Content $versionFile -Raw).Trim()
    if ($majorMinor -notmatch '^\d+\.\d+$') {
        Write-Warn "VERSION.txt should contain MAJOR.MINOR (like 0.6), it has '$majorMinor'"
        return $null
    }
    $patch = 0
    Push-Location $RepoPath
    try {
        $commit = git rev-list -1 HEAD -- VERSION.txt 2>$null
        if ($LASTEXITCODE -eq 0 -and $commit) {
            $changed = git status --porcelain -- VERSION.txt 2>$null
            if (-not $changed) {
                $count = git rev-list --count "$commit..HEAD" 2>$null
                if ($LASTEXITCODE -eq 0 -and $count) { $patch = [int]$count }
            }
        }
    } finally {
        Pop-Location
    }
    return "$majorMinor.$patch"
}

# -------------------------------------------------------------- checks ----

function Test-Command([string]$Name) {
    return [bool](Get-Command $Name -ErrorAction SilentlyContinue)
}

function Test-DockerDaemon {
    if (-not (Test-Command 'docker')) { return $false }
    docker info *> $null
    return ($LASTEXITCODE -eq 0)
}

function Get-ServerAddress {
    # The address clients connect to: GAME_SERVER_ADDRESS from .env wins, like the servers
    # do, otherwise it is the <Address> in gameServerConfig.xml
    if (Test-Path $EnvFile) {
        $m = [regex]::Match([System.IO.File]::ReadAllText($EnvFile), '(?m)^[ \t]*GAME_SERVER_ADDRESS[ \t]*=[^\r\n]*')
        if ($m.Success) {
            $value = ($m.Value -replace '^[ \t]*GAME_SERVER_ADDRESS[ \t]*=', '').Trim()
            # compose allows quotes around .env values
            if ($value.Length -ge 2 -and (($value[0] -eq '"' -and $value[-1] -eq '"') -or ($value[0] -eq "'" -and $value[-1] -eq "'"))) {
                $value = $value.Substring(1, $value.Length - 2)
            }
            if ($value) { return $value }
        }
    }
    if (-not (Test-Path $GameServerConfig)) { return $null }
    $m = [regex]::Match([System.IO.File]::ReadAllText($GameServerConfig), '<Address>([^<]*)</Address>')
    if ($m.Success) { return $m.Groups[1].Value }
    return $null
}

function Set-EnvFileAddress([string]$Value) {
    # One key in .env, the rest of the file is kept as it is
    $line = 'GAME_SERVER_ADDRESS=' + $Value
    if (Test-Path $EnvFile) {
        $content = [System.IO.File]::ReadAllText($EnvFile)
        if ($content -match '(?m)^[ \t]*GAME_SERVER_ADDRESS[ \t]*=') {
            $content = [regex]::Replace($content, '(?m)^[ \t]*GAME_SERVER_ADDRESS[ \t]*=[^\r\n]*', $line)
        } else {
            $content = $content.TrimEnd() + "`n" + $line + "`n"
        }
    } else {
        $content = $line + "`n"
    }
    [System.IO.File]::WriteAllText($EnvFile, $content, (New-Object System.Text.UTF8Encoding($false)))
}

function Test-ServerAddress([string]$Value) {
    if ($Value -match '^(\d{1,3})\.(\d{1,3})\.(\d{1,3})\.(\d{1,3})$') {
        return [int]$Matches[1] -le 255 -and [int]$Matches[2] -le 255 -and [int]$Matches[3] -le 255 -and [int]$Matches[4] -le 255
    }
    if ($Value -match '^[\d.]+$') { return $false } # it looks like an IP address but is not one
    return $Value -match '^(?!-)[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?(\.[A-Za-z0-9]([A-Za-z0-9-]*[A-Za-z0-9])?)*$'
}

function Test-LocalhostAddress([string]$Value) {
    return $Value -match '^(localhost|127(\.\d{1,3}){3}|::1|\[::1\]|0:0:0:0:0:0:0:1|0\.0\.0\.0)$'
}

function Invoke-Step {
    param([string]$Description, [scriptblock]$Action)
    Write-Info "> $Description"
    & $Action
    if ($LASTEXITCODE -ne 0) { throw "$Description (exit code $LASTEXITCODE)" }
}

# -------------------------------------------------------------- status ----

function Show-RepoStatus([string]$Name, [string]$Path, [switch]$Optional) {
    if (-not (Test-Path $Path)) {
        if ($Optional) { Write-Warn "$Name repository not found (expected at $Path)" }
        else { Write-Bad "$Name repository not found (expected at $Path)" }
        return
    }
    Write-Info "$Name : $Path"
    $gi = Get-GitInfo $Path
    if ($gi.Exists) {
        $state = if ($gi.Dirty) { 'uncommitted changes' } else { 'clean' }
        $upstream = 'no upstream'
        if ($null -ne $gi.Behind -or $null -ne $gi.Ahead) {
            $parts = @()
            if ($gi.Behind -gt 0) { $parts += "$($gi.Behind) behind" }
            if ($gi.Ahead -gt 0) { $parts += "$($gi.Ahead) ahead" }
            $upstream = if ($parts.Count) { $parts -join ', ' } else { 'up to date' }
        }
        Write-Info "  branch $($gi.Branch), $state, $upstream"
    }
    $version = Get-ProjectVersion $Path
    $versionText = if ($version) { "v$version" } else { 'unknown (VERSION.txt?)' }
    Write-Info "  version $versionText"
}

function Show-Status {
    Write-Headline 'Alloy status'

    Write-Host '  Repositories' -ForegroundColor White
    Show-RepoStatus 'alloy-server' $ServerRoot
    Show-RepoStatus 'AlloyClient' $ClientRootExpected -Optional

    Write-Host ''
    Write-Host '  Server address' -ForegroundColor White
    $address = Get-ServerAddress
    if (-not $address) {
        Write-Bad 'gameServerConfig.xml has no <Address>, clients would get nothing to connect to'
    } elseif (Test-LocalhostAddress $address) {
        Write-Warn "clients are told to connect to '$address' - that is this machine only, fine for development but players could never connect. Use 'Set the server address' in server operations"
    } else {
        Write-Ok "clients are told to connect to $address"
    }

    Write-Host ''
    Write-Host '  Docker' -ForegroundColor White
    if (-not (Test-Command 'docker')) {
        Write-Bad 'docker is not installed'
    } elseif (-not (Test-DockerDaemon)) {
        Write-Bad 'the docker daemon is not reachable (service running? user in the docker group?)'
    } else {
        Write-Ok 'daemon reachable'
        if (-not (Test-Path $ComposeFile)) {
            Write-Bad 'compose.yaml not found in the server repository'
        } else {
            Push-Location $ServerRoot
            try {
                $composeCheck = docker compose config --quiet 2>&1
                if ($LASTEXITCODE -eq 0) {
                    Write-Ok 'compose.yaml is valid'
                    docker compose ps
                } else {
                    Write-Bad "compose.yaml problem: $($composeCheck | Select-Object -First 2)"
                }
            } finally {
                Pop-Location
            }
        }
    }

    Write-Host ''
    Write-Host '  Tools' -ForegroundColor White
    if (Test-Command 'git') {
        $gitVersion = (git --version 2>$null) -replace '^git version ', ''
        Write-Ok "git $gitVersion"
    } else {
        Write-Bad 'git is not installed'
    }
    if (Test-Command 'dotnet') { Write-Ok 'dotnet SDK (needed to package the client)' }
    else { Write-Warn 'dotnet SDK not found - only needed to package the client' }
    if (Test-Command 'gh') { Write-Ok 'gh CLI (needed to publish releases)' }
    else { Write-Warn 'gh CLI not found - only needed to publish releases' }
}

# ------------------------------------------------- server setup/update ----

function Start-FirstTimeSetup {
    Write-Headline 'First-time server setup'
    Write-Host @'
  Do these on the machine that will host the servers (the VPS):

    1. Install Docker:        https://docs.docker.com/engine/install/
       Then let your user run it without sudo:
       https://docs.docker.com/engine/install/linux-postinstall/
    2. Install PowerShell 7:  https://learn.microsoft.com/powershell/scripting/install/installing-powershell
    3. Open ports 8080 (TCP, AccountServer) and 2050 (TCP, GameServer)
       in the firewall
    4. To publish client releases later, install the GitHub CLI:
       https://cli.github.com  (then: gh auth login)

  This repository must already be cloned, you are running the tool from
  it. The rest is done for you: the AlloyClient repository is cloned next
  to it if missing, you are asked which address players connect to, the
  images are built and the servers are started.
'@
    Write-Host ''
    if (-not (Confirm 'Done with the steps above?')) { Write-Warn 'Cancelled.'; return }
    Set-ServerAddress
    Start-ServerUpdate -FirstTime
}

function Start-ServerUpdate {
    param([switch]$FirstTime, [switch]$SkipPull)

    $title = if ($FirstTime) { 'Setting up the server' } else { 'Update the server' }
    Write-Headline $title

    if (-not (Test-Path $ComposeFile)) { throw "compose.yaml not found in $ServerRoot" }
    if (-not (Test-Command 'docker')) { throw 'docker is not installed, see the setup instructions' }
    if (-not (Test-DockerDaemon)) { throw 'the docker daemon is not reachable' }

    # The build context includes the client repository, its XMLs are used by the server
    if (-not $ClientRoot) {
        Write-Warn "the AlloyClient repository was not found, expected at $ClientRootExpected"
        Write-Info 'the server build uses the client XML files, so it is needed even to build the server'
        if (-not (Confirm 'Clone it now?')) { throw 'the client repository is required' }
        Push-Location (Split-Path $ServerRoot -Parent)
        try {
            git clone $ClientRepoUrl 'AlloyClient'
            if ($LASTEXITCODE -ne 0) { throw 'the clone failed' }
        } finally {
            Pop-Location
        }
        $script:ClientRoot = $ClientRootExpected
        Write-Ok 'AlloyClient cloned'
    }

    if (-not $FirstTime) {
        if (-not (Confirm 'Pull, rebuild and restart the servers? Players will be disconnected.')) {
            Write-Warn 'Cancelled.'
            return
        }
    }

    Push-Location $ServerRoot
    try {
        if (-not $SkipPull) {
            $repos = @(@{ Path = $ServerRoot; Name = 'alloy-server' }, @{ Path = $ClientRoot; Name = 'AlloyClient' })
            foreach ($repo in $repos) {
                $gi = Get-GitInfo $repo.Path
                if ($gi.Dirty) {
                    Write-Warn "$($repo.Name) has uncommitted changes, the pull may fail or mix with them"
                    if (-not (Confirm 'Continue anyway?')) { throw "cancelled before pulling $($repo.Name)" }
                }
            }

            Invoke-Step 'Pulling alloy-server' { git pull --ff-only }
            Invoke-Step 'Pulling AlloyClient' { git -C $ClientRoot pull --ff-only }
        }

        Invoke-Step 'Building the images (this can take a while)' { docker compose build --pull }

        $running = docker compose ps -q 2>$null
        if ($running) {
            Invoke-Step 'Stopping the servers (this saves the players)' { docker compose stop gameserver accountserver }
        }

        Invoke-Step 'Backing up the database' {
            docker compose run --rm --no-deps accountserver sh -c 'cd data && for file in alloy.db alloy-log.db; do rm -f "$file.bak"; if [ -f "$file" ]; then cp "$file" "$file.bak"; fi; done'
        }

        try {
            Invoke-Step 'Starting the servers' { docker compose up -d --remove-orphans --wait }
        } catch {
            Write-Host ''
            Write-Warn 'Something did not start, the last lines of the logs:'
            docker compose logs --tail 40
            throw
        }

        Invoke-Step 'Cleaning the old images' { docker image prune -f --filter label=project=alloy-server }

        Write-Host ''
        Write-Ok 'The server is running.'
        docker compose ps
    } finally {
        Pop-Location
    }
}

function Set-ServerAddress {
    $current = Get-ServerAddress
    Write-Host ''
    Write-Info 'The server list tells clients where to connect for the game.'
    if ($current) { Write-Info "Current value: $current" }
    $prompt = if ($current) { "  IP address or domain (Enter = keep '$current')" } else { '  IP address or domain' }
    while ($true) {
        $answer = (Read-Host $prompt).Trim()
        if (-not $answer) {
            if ($current) { Write-Info 'Kept the current value.' } else { Write-Warn 'Cancelled.' }
            return
        }
        if (Test-ServerAddress $answer) { break }
        Write-Warn "'$answer' is not an IP address or a domain, try again"
    }
    if (Test-LocalhostAddress $answer -and -not (Confirm "'$answer' only works on this machine, players could never connect. Use it anyway?")) {
        Write-Warn 'Cancelled.'
        return
    }

    # The servers read GAME_SERVER_ADDRESS from their environment and Docker takes it from
    # .env, which is not part of the repository: git stays clean and the config file keeps
    # the development address
    Set-EnvFileAddress $answer
    Write-Ok "Saved GAME_SERVER_ADDRESS=$answer to .env"

    # Containers only see environment variables when they are created, a restart is not enough
    $running = $null
    if (Test-DockerDaemon -and (Test-Path $ComposeFile)) {
        Push-Location $ServerRoot
        try { $running = docker compose ps -q 2>$null } finally { Pop-Location }
    }
    if ($running) {
        Write-Info 'The running servers keep the old address until they are recreated.'
        Start-ServerUpdate -SkipPull
    }
}

# --------------------------------------------------- server operations ----

function Invoke-DockerOps {
    param([scriptblock]$Action)
    if (-not (Test-Path $ComposeFile)) { Write-Bad 'compose.yaml not found, this runs on the machine hosting the servers'; return }
    if (-not (Test-Command 'docker')) { Write-Bad 'docker is not installed, this runs on the machine hosting the servers'; return }
    if (-not (Test-DockerDaemon)) { Write-Bad 'the docker daemon is not reachable'; return }

    Push-Location $ServerRoot
    try {
        & $Action
    } finally {
        Pop-Location
    }
}

function Restart-Servers {
    Invoke-DockerOps {
        Invoke-Step 'Restarting' { docker compose restart }
        docker compose ps
    }
}

function Show-Logs {
    Write-Host '  1. gameserver'
    Write-Host '  2. accountserver'
    Write-Host '  3. both'
    $choice = Read-Choice 3
    $service = switch ($choice) {
        1 { 'gameserver' }
        2 { 'accountserver' }
        default { $null }
    }
    $tailText = (Read-Host '  Lines to show (Enter = 100)').Trim()
    $tail = 100
    $parsed = 0
    if ($tailText -and [int]::TryParse($tailText, [ref]$parsed) -and $parsed -gt 0) { $tail = $parsed }

    Invoke-DockerOps {
        $logArgs = @('logs', '--tail', "$tail")
        if ($service) { $logArgs += $service }
        docker compose @logArgs
    }
}

function Set-AdminAccount([bool]$Make) {
    $name = (Read-Host '  Account name').Trim()
    if (-not $name) { Write-Warn 'Cancelled.'; return }
    Invoke-DockerOps {
        if ($Make) {
            Write-Info 'The account must exist and must not be in game.'
            Invoke-Step "Making $name an admin" { docker compose exec accountserver ./AccountServer --admin $name }
        } else {
            Invoke-Step "Removing admin from $name" { docker compose exec accountserver ./AccountServer --remove-admin $name }
        }
    }
}

function Backup-Database {
    Invoke-DockerOps {
        New-Item -ItemType Directory -Path $BackupsDir -Force | Out-Null
        $dest = Join-Path $BackupsDir ('db-' + (Get-Date -Format 'yyyyMMdd-HHmmss'))
        $stopFirst = Confirm 'Stop the servers while copying? (recommended)'
        if ($stopFirst) {
            Invoke-Step 'Stopping the servers' { docker compose stop gameserver accountserver }
        }
        try {
            Invoke-Step 'Copying the database' { docker compose cp accountserver:/app/data $dest }
        } finally {
            if ($stopFirst) {
                Invoke-Step 'Starting the servers' { docker compose up -d }
            }
        }
        Write-Ok "Saved to $dest"
    }
}

function Show-ServerOps {
    while ($true) {
        Show-Menu 'Server operations' @(
            'Restart the servers',
            'Rebuild and restart (without pulling)',
            'View the logs',
            'Make an account admin',
            'Remove admin',
            'Back up the database',
            'Set the server address'
        )
        $choice = Read-Choice 7 -Help
        switch ($choice) {
            '?' { Show-Help }
            1 { Invoke-Flow 'Restart' { Restart-Servers } }
            2 { Invoke-Flow 'Rebuild' { Start-ServerUpdate -SkipPull } }
            3 { Invoke-Flow 'Logs' { Show-Logs } }
            4 { Invoke-Flow 'Admin' { Set-AdminAccount $true } }
            5 { Invoke-Flow 'Remove admin' { Set-AdminAccount $false } }
            6 { Invoke-Flow 'Backup' { Backup-Database } }
            7 { Invoke-Flow 'Set the server address' { Set-ServerAddress } }
            0 { return }
        }
    }
}

# ------------------------------------------------------- client packages ----

function Build-ClientPackage {
    param([string]$Rid)

    $version = Get-ProjectVersion $ClientRoot
    if (-not $version) { throw 'cannot determine the client version, is VERSION.txt there?' }

    $gi = Get-GitInfo $ClientRoot
    if ($gi.Dirty) {
        Write-Warn 'the client repository has uncommitted changes: they are built into the package, but the version does not show them'
    }

    $project = Join-Path $ClientRoot 'AlloyClient/AlloyClient.csproj'
    if (-not (Test-Path $project)) { throw "the client project was not found at $project" }
    $solutionDir = ($ClientRoot.TrimEnd('\', '/')) + '/' # MSBuild wants the trailing separator
    Write-Info "> Building $Rid (this can take a while)"
    dotnet build $project -c Release -r $Rid "-p:SolutionDir=$solutionDir"
    if ($LASTEXITCODE -ne 0) { throw "the build failed (exit code $LASTEXITCODE)" }

    $outDir = Join-Path $ClientRoot "AlloyClient/bin/Release/net10.0/$Rid" # the TFM is in AlloyClient.csproj
    $app = if ($Rid -eq 'win-x64') { 'AlloyClient.exe' } else { 'AlloyClient' }
    if (-not (Test-Path (Join-Path $outDir $app))) { throw "the build output was not found in $outDir" }

    New-Item -ItemType Directory -Path $PackagesDir -Force | Out-Null
    $zipPath = Join-Path $PackagesDir "AlloyClient-$version-$Rid.zip"
    Write-Info '> Zipping'
    Compress-Archive -Path (Join-Path $outDir '*') -DestinationPath $zipPath -Force
    $sizeMb = [Math]::Round((Get-Item $zipPath).Length / 1MB, 1)
    Write-Ok "$zipPath ($sizeMb MB)"
}

function Start-ClientPackaging {
    # Invoke-Flow pauses on the way out, no Pause-Back in here
    if (-not $ClientRoot) { Write-Bad "the AlloyClient repository was not found (expected at $ClientRootExpected)"; return }
    if (-not (Test-Command 'dotnet')) { Write-Bad 'the .NET SDK is not installed'; return }

    while ($true) {
        Show-Menu 'Package the client' @(
            'Windows (win-x64)',
            'Linux (linux-x64)',
            'Both'
        )
        $choice = Read-Choice 3 -Help
        if ($choice -eq '?') { Show-Help; continue }
        if ($choice -eq 0) { return }

        $rids = switch ($choice) {
            1 { @('win-x64') }
            2 { @('linux-x64') }
            3 { @('win-x64', 'linux-x64') }
            default { @() }
        }
        foreach ($rid in $rids) {
            try {
                Build-ClientPackage $rid
            } catch {
                Write-Host ''
                Write-Bad $_.Exception.Message
            }
        }
        return
    }
}

# ------------------------------------------------------ client releases ----

function Build-UpdateManifest {
    param([string]$Version, [string]$Repo, [string]$Tag, [System.IO.FileInfo[]]$Zips)

    $packages = [ordered]@{}
    foreach ($zip in $Zips) {
        if ($zip.Name -match '-(win-x64|linux-x64)\.zip$') {
            $platform = if ($Matches[1] -eq 'win-x64') { 'windows' } else { 'linux' }
            $packages[$platform] = [ordered]@{
                file   = $zip.Name
                size   = $zip.Length
                sha256 = (Get-FileHash $zip.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
                url    = "https://github.com/$Repo/releases/download/$Tag/$($zip.Name)"
            }
        }
    }

    $json = [ordered]@{
        version  = $Version
        packages = $packages
    } | ConvertTo-Json -Depth 5

    $path = Join-Path $PackagesDir 'latest.json'
    [System.IO.File]::WriteAllText($path, $json)
    return $path
}

function Start-ClientPublish {
    Write-Headline 'Publish a client release'
    if (-not $ClientRoot) { Write-Bad "the AlloyClient repository was not found (expected at $ClientRootExpected)"; return }
    if (-not (Test-Command 'gh')) { Write-Bad 'the GitHub CLI is not installed: https://cli.github.com'; return }

    Push-Location $ClientRoot
    try {
        gh auth status *> $null
        if ($LASTEXITCODE -ne 0) { Write-Bad 'gh is not authenticated, run: gh auth login'; return }

        $repoInfo = gh repo view --json nameWithOwner,visibility 2>$null
        if ($LASTEXITCODE -ne 0 -or -not $repoInfo) { Write-Bad 'could not read the repository, is this a clone of it?'; return }
        $repo = $repoInfo | ConvertFrom-Json
        if ($repo.visibility -eq 'PRIVATE') {
            Write-Warn "the repository is private, players cannot download from it: https://github.com/$($repo.nameWithOwner)/settings"
        }

        $version = Get-ProjectVersion $ClientRoot
        if (-not $version) { throw 'cannot determine the client version, is VERSION.txt there?' }
        $gi = Get-GitInfo $ClientRoot
        if ($gi.Dirty) {
            Write-Warn 'the repository has uncommitted changes: the release points at the last commit, not at what is on disk'
        }

        $zips = @()
        foreach ($rid in @('win-x64', 'linux-x64')) {
            $zip = Join-Path $PackagesDir "AlloyClient-$version-$rid.zip"
            if (Test-Path $zip) { $zips += Get-Item $zip }
            else { Write-Warn "no $rid package for version $version, package it first" }
        }
        if (-not $zips.Count) { Write-Bad 'nothing to upload'; return }

        $tag = "v$version"
        $sha = (git rev-parse HEAD).Trim()
        $manifestPath = Build-UpdateManifest -Version $version -Repo $repo.nameWithOwner -Tag $tag -Zips $zips
        $assets = @($zips.FullName) + $manifestPath
        $majorMinor = $version.Split('.')[0] + '.' + $version.Split('.')[1]
        $notes = "Alloy Client $version`n`nUnzip the package for your platform into an empty folder and run the game.`nWorks with servers of MAJOR.MINOR $majorMinor."

        Write-Host ''
        Write-Info "Repository: $($repo.nameWithOwner)"
        Write-Info "Release:    $tag (commit $($sha.Substring(0, [Math]::Min(8, $sha.Length))))"
        foreach ($asset in $assets) { Write-Info "Asset:      $(Split-Path $asset -Leaf)" }
        Write-Info ''
        Write-Info 'The release notes tell players to unzip into an empty folder.'
        if (-not (Confirm "`nUpload?")) { Write-Warn 'Cancelled.'; return }

        gh release view $tag --json tagName *> $null
        if ($LASTEXITCODE -eq 0) {
            if (-not (Confirm "The release $tag already exists, replace its assets?")) { return }
            gh release upload $tag $assets --clobber
            if ($LASTEXITCODE -ne 0) { throw 'gh release upload failed' }
            gh release edit $tag --notes $notes
            if ($LASTEXITCODE -ne 0) { throw 'gh release edit failed' }
        } else {
            gh release create $tag --target $sha --title "Alloy Client $version" --notes $notes $assets
            if ($LASTEXITCODE -ne 0) { throw 'gh release create failed' }
        }

        $urlInfo = gh release view $tag --json url 2>$null
        if ($LASTEXITCODE -eq 0 -and $urlInfo) {
            $url = ($urlInfo | ConvertFrom-Json).url
            Write-Ok "Published: $url"
        } else {
            Write-Ok 'Published.'
        }
    } finally {
        Pop-Location
    }
}

# ----------------------------------------------------------------- main ----

function Show-MainMenu {
    Clear-Screen
    Write-Host ''
    Write-Line '  Alloy deploy tool' 'Cyan'
    Write-Line ('  ' + ('=' * 19)) 'DarkGray'

    $serverVersion = Get-ProjectVersion $ServerRoot
    $clientVersion = $null
    if ($ClientRoot) { $clientVersion = Get-ProjectVersion $ClientRoot }
    $serverText = if ($serverVersion) { "v$serverVersion" } else { '?' }
    $clientText = if ($clientVersion) { "v$clientVersion" } else { 'not found' }
    Write-Host "  server $serverText    client $clientText" -ForegroundColor DarkGray
    Write-Host ''
    Write-Host '    1. Status and checks'
    Write-Host '    2. First-time server setup'
    Write-Host '    3. Update the server (pull, build, restart)'
    Write-Host '    4. Package the client'
    Write-Host '    5. Publish a client release (GitHub)'
    Write-Host '    6. Server operations'
    Write-Host ''
    Write-Line '    0. Exit' 'DarkGray'
    Write-Line '    ?. Help' 'DarkGray'
    Write-Host ''
}

if ($ChecksOnly) {
    Show-Status
    return
}

while ($true) {
    Show-MainMenu
    $choice = Read-Choice 6 -Help
    switch ($choice) {
        '?' { Show-Help }
        1 { Invoke-Flow 'Status' { Show-Status } }
        2 { Invoke-Flow 'Setup' { Start-FirstTimeSetup } }
        3 { Invoke-Flow 'Update' { Start-ServerUpdate } }
        4 { Invoke-Flow 'Packaging' { Start-ClientPackaging } }
        5 { Invoke-Flow 'Publish' { Start-ClientPublish } }
        6 { Show-ServerOps }
        0 {
            Clear-Screen
            Write-Host '  Bye.'
            return
        }
    }
}
