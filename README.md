# Tic-Tac-Toe

Tic-Tac-Toe against the computer, played directly on the display keys of the Logitech MX Creative Keypad
(Logi Actions SDK plugin). You are **X** (cyan), the computer is **O** (orange).

<p align="center"><img src="docs/images/menu.png" width="250" alt="Menu"> &nbsp; <img src="docs/images/board-won.png" width="250" alt="A won game"></p>

**User manual:** [English](docs/USER_MANUAL.md) · [Français](docs/MANUEL_UTILISATEUR.md)

## Setup in Logi Options+

Install the plugin from the Logi Marketplace, or download `TicTacToe.lplug4` from the
[latest release](https://github.com/FredGagne35/TicTacToe/releases/latest) and double-click it.

From the **Tic-Tac-Toe** actions, drop **Tic-Tac-Toe** on any key. That single key is the whole game.

## Menu

Pressing the key opens the menu on the 9 keys:

| | | |
|---|---|---|
| **Play** (green triangle) | **Difficulty** (1 to 3 pips) | **First player** (X, O, or both in turn) |
| Your wins (X) | Computer's wins (O) | Draws (=) |
| **Reset score** (press twice) | | **Quit** |

- **Play** continues the game in progress, or starts a new one.
- **Difficulty** cycles Easy → Medium → Unbeatable. **First player** cycles alternate → you → computer.
  Changing either one abandons the game in progress.
- **Reset score** turns red after a first press; press it again within 3 seconds to confirm.
- Difficulty, first player and score are kept between sessions.

## Playing

- Press an empty cell to play. The computer answers after a short pause; its last move has a lighter background.
- When the game ends, the winning line turns green (you won) or red (you lost); a draw dims the whole board.
  Press any cell to start a new game.
- Long press any cell to return to the menu. The game in progress is kept.

| Difficulty | Computer |
|---|---|
| Easy | Wins when it can, otherwise plays at random |
| Medium | Wins or blocks when it can, otherwise plays the best move 60% of the time |
| Unbeatable | Perfect play (minimax): the best you can get is a draw |

## Development

Requirements: .NET 10 SDK, Logi Options+ with the Logi Plugin Service, LogiPluginTool
(`dotnet tool install -g LogiPluginTool`).

```powershell
cd src
dotnet build                      # Debug build, linked into the plugin service and reloaded
dotnet build -c Release           # Release build
logiplugintool pack ..\bin\Release ..\TicTacToe.lplug4
logiplugintool verify ..\TicTacToe.lplug4
```

Debug builds only: create an empty file named `dump-icons` at the repository root, rebuild,
and every tile is exported as PNG into `icons\` (including the 256×256 plugin icon).
Then run `tools\Build-DocImages.ps1` to rebuild the user manual pictures in `docs\images\`.

### Layout

| Path | Content |
|---|---|
| `src/TicTacToePlugin.cs` | Plugin entry point; owns the game |
| `src/TicTacToe/TicTacToeGame.cs` | Game state, turns, score (thread-safe) |
| `src/TicTacToe/TicTacToeAi.cs` | Rules and computer opponent (pure functions) |
| `src/TicTacToe/TicTacToeTiles.cs` | Tile drawing (no text, so nothing to translate) |
| `src/TicTacToe/TicTacToeFolder.cs` | The game key: menu and board screens |
| `src/package/localization/` | Action name translations (XLIFF) |
| `docs/` | User manual (English and French) and its pictures |
| `tools/Build-DocImages.ps1` | Builds the manual pictures from the exported tiles |

## License

MIT, see [LICENSE](LICENSE).
