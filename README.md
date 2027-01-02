<p align="center">
  <img src="./Imagotype.png" alt="Alloy" height="200">
</p>

<p align="center">
Alloy Server is a Realm of the Mad God server emulator for the private server community. Meant for anyone who wants to play around with a few friends, learn how it works, and/or maybe start their own game project in the private server space.
</p>

## Introduction
Alloy Server is the required backend for the [Alloy Client](https://github.com/NotTheLegend/AlloyClient), these projects are meant to run together out of the box. The pillars that guide the design decisions behind every component in this project are **performance, simplicity, and maintainability**.

### How it runs
The server is designed to run on a single machine. There are two services: **AccountServer and GameServer**. The AccountServer listens to HTTP requests regarding account information or out-of-game operations. Anything that happens in-game is handled by the GameServer, managing the worlds, entities, and all gameplay logic. Both share the same database file, and talk to each other through RPC. The AccountServer accepts more than one GameServer, but the server list only shows one for now.

The game ticks 20 times per second by default. Entities in different worlds are updated in parallel, each world only by one thread at a time. They are split into components, and the map into chunks, so each player only has to look at what's around them.

### What's in it
- **Worlds:** Nexus, realms with setpieces and events, vault, guild halls, Cloth Bazaar, and the classic dungeons up to the Shatters and Lost Halls.
- **Enemies:** behaviors written in C# as state machines. They can be reloaded without restarting the server, with `/reloadbehaviors`.
- **Players:** class abilities, stats, fame, deaths and legends, trading, guilds and parties.
- **Validation:** the server checks the hits that clients report.
- **Commands:** for players, moderators and admins, with a rank for each one.
- **Map testing:** maps from the client's editor can be played right away in a test world.

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- Tools used for development:
   - Visual Studio / JetBrains Rider
   - GitHub Desktop (recommended)
   - Notepad++ (optional)

### Build & Run
<!-- TODO: link the setup video here -->
Alloy is designed to **work out of the box** with its companion C# client,
[NotTheLegend/AlloyClient](https://github.com/NotTheLegend/AlloyClient). The server uses the client's XML files,
so **both repositories have to be in the same folder**, even if you only want to build the server:

```pwsh
# 1. Clone both projects next to each other
git clone https://github.com/NotTheLegend/AlloyClient.git
git clone https://github.com/Zolmex/alloy-server.git

# 2. Build the whole solution
cd alloy-server
dotnet build RealmServer.sln

# 3. Start the AccountServer, always before the GameServer
cd bin/debug/net10.0
./AccountServer

# 4. In another terminal, start the GameServer from the same folder
./GameServer

# 5. In another terminal, from the folder with both projects, build and start the client
cd AlloyClient
dotnet build AlloyTk.sln
cd AlloyClient/bin/Debug/net10.0
./AlloyClient
```

On Linux the client needs Wine to build, see [its README](https://github.com/NotTheLegend/AlloyClient#build--run).

All of them have to be started from the folder they were built in, that's where they look for their resources.
The first time you run the server an `alloy.db` file is created in its folder, this is your database storage.

### Default ports
| Service     | Port  | Config file                         |
|-------------|-------|-------------------------------------|
| AccountServer   | 8080  | `Common/Resources/Config/Data/appEngineConfig.xml` |
| GameServer  | 2050  | `Common/Resources/Config/Data/gameServerConfig.xml` |

Tune capacity (`MaxPlayers`, `MaxClientsPerIP`, `TPS`, `RealmCount`) in `gameServerConfig.xml`. Uncomment `<AdminOnly/>` to only let
admins in, or `<Profiler/>` to log how long each system takes. These files are copied when building, so build again after changing them.

Other files in the same folder have the rest of the settings, like what new accounts and characters start with, or the events in the realm.

### Making an admin account
Register the account in the client, close the client, and run this from the folder with the built server
(where `alloy.db` is). The servers can stay open, but the account can't be in game:

```pwsh
./AccountServer --admin YourName
```

Use `--remove-admin` to undo it. Admins can use every command, type `/commands` in the chat to list them.

### Versions
The client and the server each have their own `VERSION.txt` with MAJOR.MINOR, change it by hand. PATCH is the number of commits since
that file last changed, the build counts it.

They are two independent versions: the server only lets in clients with the same MAJOR.MINOR, PATCH is only for hotfixes and doesn't
affect compatibility. When a change breaks older clients, raise MAJOR.MINOR in both.

### Hosting the server
It runs on a Linux VPS with Docker. Players connect to the VPS directly, to both servers' ports.

1. Open ports 8080 (TCP, AccountServer) and 2050 (TCP, GameServer) in the VPS's firewall.
2. On the VPS, install [Docker](https://docs.docker.com/engine/install/) and let your user [run it without sudo](https://docs.docker.com/engine/install/linux-postinstall/). Clone both repositories next to each other:

```sh
git clone https://github.com/NotTheLegend/AlloyClient.git
git clone https://github.com/Zolmex/alloy-server.git
cd alloy-server
```

3. Start it with the [Deploy tool](./Deploy/README.md), "First-time server setup". On Linux it needs [PowerShell 7](https://learn.microsoft.com/powershell/scripting/install/installing-powershell):

```sh
pwsh ./Deploy/Deploy.ps1
```

The setup asks which address players connect to — the address the server list sends to clients — and saves it to `.env` on the VPS, which Docker passes to the servers. Nothing is committed: during development the servers use the `<Address>` in `Common/Resources/Config/Data/gameServerConfig.xml`, in production the `.env` value wins. `127.0.0.1` only works on the machine itself. The AccountServer's `<Address>` in `appEngineConfig.xml` is only its bind address, and the Dockerfile already changes it to `*` inside the image, so leave it alone.

To update it, push your changes and run the tool there again, "Update the server". It pulls both repositories, builds them,
and only then restarts the servers. The database stays in a Docker volume, and a copy from before each update is left next to it.

```sh
docker compose logs -f gameserver
docker compose exec accountserver ./AccountServer --admin YourName
docker compose cp accountserver:/app/data ./backup   # copies the database, stop the servers first
```

Change the settings in the repository and not on the VPS, or it won't be able to pull. The server address is the exception, it lives in `.env` on the VPS.
If only behaviors changed, `git pull` and `/reloadbehaviors` are enough.

## Contributing

Small contributions are always welcome. I'm not gonna read +50 changed files PRs so don't even try.

- Issues: Report a bug, mistake, or concern with the project or how the project works.
- Pull requests: Bug fixes, optimizations, documentation updates. Always target `dev` branch.

### Where things are
| Folder | What's in it |
|--------|--------------|
| `AccountServer` | HTTP request handlers: accounts, characters, guilds and legends |
| `GameServer/Game/Worlds` | Worlds, their maps and chunks |
| `GameServer/Game/Entities` | Entity components, the systems that update them, abilities and behaviors |
| `GameServer/Game/Network` | Connections and packets |
| `GameServer/Game/Chat` | Chat and commands |
| `Common/Database` | Database access and models |
| `Common/Resources` | Configs, maps, and what reads the XMLs |

## Credits

### Lead Developer
- [Zolmex](https://github.com/Zolmex)

### With help from
- [nekoT](https://github.com/EtichBruh)
- [realm-server](https://github.com/dhojka7/realm-server) — inspiration and code
  snippets referenced inside the source.
- [NR-Core](https://github.com/cp-nilly/NR-CORE/) — some utilities.

### Original game content
Assets, maps, and other content from the original game were taken from:
- [RotMG-Flash-Client](https://github.com/Zolmex/RotMG-Flash-Client)
- [betterSkillys](https://github.com/kaos00723/betterSkillys)
- [Valor-Server](https://github.com/Omniraptyr/Valor-Server)
- [vanilla-7.0](https://github.com/UniverseRealms/vanilla-7.0)
- [TKR-Source](https://github.com/Slendergo/TKR-Source)
- [TidanRealms](https://github.com/ppmaks/TidanRealms-)

### Thanks to
Programmers and content developers of **Astrum**. Without Astrum, this project
wouldn't exist.

- [patpot](https://github.com/patpot) — Programmer
- [minuie](https://github.com/minuie) — Programmer
- [Shmitty](https://github.com/Shmitttty) — Artist and programmer
- [Pixyde](https://github.com/Pixyde) — Programmer
- [Nevrine](https://github.com/Nevrinee) — Content
- [Panny](https://github.com/ExtraPanny) — Content
- [Evil](https://github.com/itsEvil) — Programmer
- **unwised** — Artist

## License

Alloy is released under the **MIT License**. See [`LICENSE`](./LICENSE) for the
full text.
