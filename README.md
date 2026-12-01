# Multiplayer Minesweeper

Co-op Minesweeper where a whole lobby clears one shared board together, in real time.

One player hosts, everyone else joins through a small dedicated relay server, and the group plays the same board while watching each other's cursors move. There's also a solo mode.

Built in C# (.NET 6) with [Raylib-cs](https://github.com/ChrisDill/Raylib-cs) for graphics and audio and [Riptide Networking](https://github.com/RiptideNetworking/Riptide) for networking.

![A three-player co-op game in progress, with the other players' cursors visible](docs/shot-1.webp)

| Game options | Waiting lobby |
|---|---|
| ![The game options screen](docs/shot-2.webp) | ![The waiting lobby](docs/shot-3.webp) |

## Features

- **Co-op multiplayer:** everyone plays one shared board, and you can see every player's cursor live.
- **Host-authoritative:** the host's client owns the board. The dedicated server relays inputs and game state between players and never runs the game itself.
- **Two kinds of traffic:** cursor positions are sent as unreliable messages (a dropped one doesn't matter, the next one replaces it). Tile opens, flags and chords go over reliable messages.
- **Passwords:** an *access password* controls who can host on the server, and an optional *game password* controls who can join. A client that doesn't verify within half a second is disconnected.
- **Late joining:** players who join mid-game receive the current board and drop straight in.
- **Solo mode** with custom board width, height and mine count, plus chording, music and win/lose sounds.
- **Hand-built GUI layer:** buttons, labels and text inputs written on top of raylib's drawing functions, with layouts that adapt when the window is resized.

## Controls

| Input | Action |
|---|---|
| Left click | Open a tile |
| Right click on a closed tile | Place or remove a flag |
| Right click on a number | Chord: open every neighbour when the right number of flags is placed around it |

## How it works

```
 ┌────────────┐                         ┌────────────┐
 │  Host      │◄──── game state ───────►│  Dedicated │◄──── game state ────► Client 1
 │  (owns the │      cursor positions   │  server    │      cursor positions  Client 2
 │   board)   │◄──── player inputs ─────│  (relay)   │◄──── player inputs ─── ...
 └────────────┘                         └────────────┘
```

1. The host connects to the server with the access password and sets the game password and board settings.
2. Clients connect and send the game password. The server checks it and tells the host who joined.
3. When a client clicks a tile, the click goes to the host through the server. The host applies it to the board and the result is broadcast back to everyone.
4. Every player's cursor position is streamed continuously, so everyone sees everyone else moving.

The server listens on **UDP port 9991** and allows up to **20** connections.

## Project layout

```
multiplayer minesweeper/
├── multiplayer minesweeper/
│   ├── Multiplayer_Minesweeper/       Game client source (Visual Studio solution)
│   │   └── Multiplayer_Minesweeper/
│   │       ├── Game.cs                Window, main loop, scene switching
│   │       ├── Scenes/                Main menu, game options, lobby, solo and multiplayer boards
│   │       ├── Minesweeper/           Board logic and networking
│   │       └── Gui/                   Button, Label, Textbox
│   └── multiplayer minesweepr/
│       └── assets/                    Tile sprites, window icon, music and sound effects
└── minesweeper server/
    └── minesweeper_server/            Dedicated relay server source
```

## Running it

### Requirements

- Windows (the client loads its assets with Windows-style paths)
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or Visual Studio 2022

NuGet restores Raylib-cs and Riptide automatically on the first build.

### 1. Start the server

```bash
cd "minesweeper server/minesweeper_server/minesweeper_server"
dotnet build
```

Create a file called `password.txt` next to the built server (`bin/Debug/net6.0/`) containing the access password (max 10 characters, letters and digits). Leave it empty to let anyone host. The server won't start without this file.

```bash
cd bin/Debug/net6.0
dotnet minesweeper_server.dll
```

While it runs, the server console accepts `start`, `stop`, `restart` and `exit`.

If players are connecting over the internet, forward UDP port 9991 to the machine running the server.

### 2. Run the game

Build the client:

```bash
cd "multiplayer minesweeper/Multiplayer_Minesweeper/Multiplayer_Minesweeper"
dotnet build
```

Then copy the `assets/` folder from `multiplayer minesweeper/multiplayer minesweepr/` into `bin/Debug/net6.0/` and run `Multiplayer_Minesweeper.exe` from there.

### 3. Play

- **Solo:** set the board width (max 35), height (max 21) and number of mines, then click **Start Solo**.
- **Host:** fill in the board settings, the server hostname or IP, the server's access password and an optional game password, then click **Host Game**. Start the game from the lobby once everyone's in.
- **Join:** enter the server hostname or IP and the game password, then click **Join Game**.
