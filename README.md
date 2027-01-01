# StardewSelfHost

> An always-on Stardew Valley co-op server for ARM64 Linux. Built on a Raspberry Pi 5.

<p align="center">
  <img src="docs/farm.png" alt="A farm running on the server, on the first day of fall" width="760" />
</p>

The host is a hidden bot, so the farm is there whenever you want to play and nobody has to leave their PC on. Everyone
joins as a farmhand.

- Time stays frozen while nobody is online
- The host goes to bed when you do
- The server stops when idle and backs up saves daily

## Requirements

**Server:** ARM64 Linux with [Docker Compose](https://docs.docker.com/compose/install/).

**Your PC:** Stardew Valley 1.6.15, the [SMAPI 4.5.2](https://github.com/Pathoschild/SMAPI/releases) installer,
[.NET SDK](https://dotnet.microsoft.com/download), [Node.js](https://nodejs.org/) and a clone of this repository.

**Save:** a co-op farm with a cabin for each player.

## Quick Start

Replace `SERVER` with your server's address, and `<game>` with your Stardew Valley folder.

### 1. Clone on the server

```bash
git clone https://github.com/Sid110307/StardewSelfHost.git /opt/stardew
cd /opt/stardew
mkdir -p game/Mods/HeadlessHost config/StardewValley/Saves backups
```

### 2. Copy the game and SMAPI

On your PC, from `<game>`:

```bash
tar -X <repo>/tools/game.exclude -cf - . | ssh root@SERVER 'tar -xf - -C /opt/stardew/game'
```

Unzip `internal/linux/install.dat` from the SMAPI installer, then from the unzipped folder:

```bash
tar --exclude=./StardewModdingAPI --exclude=./unix-launcher.sh \
    --exclude=./StardewModdingAPI.runtimeconfig.json \
    -cf - . | ssh root@SERVER 'tar -xf - -C /opt/stardew/game'
```

### 3. Make it run on ARM64

On your PC, from the repository:

```bash
ssh root@SERVER 'cd /opt/stardew/game && ls *.dll' > present.txt
node tools/mkdeps/mkdeps.js "<game>/Stardew Valley.deps.json" present.txt deps.json
scp deps.json "root@SERVER:/opt/stardew/game/Stardew Valley.deps.json"
scp deps.json root@SERVER:/opt/stardew/game/StardewModdingAPI.deps.json
```

On the server:

```bash
cp natives/*.so game/
git checkout game/StardewModdingAPI.runtimeconfig.json game/StardewModdingAPI.exe.config
docker build -t stardew-host .
sh tools/anycpu/patch.sh
```

### 4. Add the host mod and your save

On your PC:

```bash
dotnet build src/HeadlessHost -c Release -p:GamePath="<game>"
scp src/HeadlessHost/bin/Release/net6.0/HeadlessHost.dll src/HeadlessHost/manifest.json \
    root@SERVER:/opt/stardew/game/Mods/HeadlessHost/
```

Copy your save folder into `config/StardewValley/Saves/` on the server. Then copy the mod config and set `SaveName` to
the folder's name:

```bash
cp src/HeadlessHost/config.json game/Mods/HeadlessHost/
vi game/Mods/HeadlessHost/config.json
```

### 5. Start

```bash
cp playit.env.example playit.env   # add your playit.gg key
chmod 600 playit.env
docker compose up -d
cp scripts/* /usr/bin/ && chmod +x /usr/bin/sdv /usr/bin/stardew-*
sdv status
```

Join at `SERVER:24642`, or through a [playit.gg](https://playit.gg/) UDP tunnel to port `24642`. Without playit, remove its
service from `compose.yml`.

For idle stop and daily backups, add the lines in [crontab](crontab). Idle stop sends alerts through a `notify` command
that you provide.

## Usage

| Command                   | Does                                  |
|---------------------------|---------------------------------------|
| `sdv status`              | Date, time and who is online          |
| `sdv freeze on\|off\|auto`  | Freeze or run time                    |
| `sdv time 0600`           | Set the clock                         |
| `sdv log 50`              | Show the server log                   |
| `stardew-console`         | SMAPI console, leave with `Ctrl-b d`  |

In the game chat, `!freeze` and `!status` work too.

> [!IMPORTANT]
> The game only saves when a day ends. Restarting mid-day loses that day.

## License

[MIT](LICENSE). Stardew Valley and its art belong to ConcernedApe; the game is not included. Bundled libraries keep their own
licenses.
