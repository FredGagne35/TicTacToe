# Tic-Tac-Toe – User manual

**English** · [Français](MANUEL_UTILISATEUR.md)

Play Tic-Tac-Toe against the computer directly on the display keys of your Logitech MX Creative Keypad.
You are **X** (cyan), the computer is **O** (orange).

<p align="center"><img src="images/board-playing.png" width="290" alt="A game in progress on the keypad"></p>

## Contents

1. [Requirements](#requirements)
2. [Installation](#installation)
3. [Putting the game on a key](#putting-the-game-on-a-key)
4. [The menu](#the-menu)
5. [Playing a game](#playing-a-game)
6. [Difficulty levels](#difficulty-levels)
7. [Who starts](#who-starts)
8. [Score](#score)
9. [Questions and troubleshooting](#questions-and-troubleshooting)
10. [Support](#support)

## Requirements

- A Logitech **MX Creative Keypad** (MX Creative Console).
- **Logi Options+** on Windows, with the Logi Plugin Service (installed with Logi Options+).

## Installation

- **From the Logi Marketplace**: search for **Tic-Tac-Toe** and install it.
- **From GitHub**: download `TicTacToe.lplug4` from the
  [latest release](https://github.com/FredGagne35/TicTacToe/releases/latest), then double-click the file
  and confirm the installation.

## Putting the game on a key

1. Open **Logi Options+** and select your MX Creative Keypad.
2. In the list of actions, open **Tic-Tac-Toe**.
3. Drag the **Tic-Tac-Toe** action onto any key.

<img src="images/key-launch.png" width="64" alt="Game key"> The key now shows a small game board.
This single key holds the whole game: there is nothing else to set up.

Press it to open the game. The game takes over the 9 keys and always opens on its menu.

## The menu

<p align="center"><img src="images/menu.png" width="290" alt="The menu on the 9 keys"></p>

| Key | | What it does |
|---|---|---|
| <img src="images/key-play.png" width="56" alt=""> | **Play** | Continues the game in progress, or starts a new one if there is none. |
| <img src="images/key-difficulty-medium.png" width="56" alt=""> | **Difficulty** | Each press switches to the next level: Easy → Medium → Unbeatable → Easy. See [Difficulty levels](#difficulty-levels). |
| <img src="images/key-first-alternate.png" width="56" alt=""> | **Who starts** | Each press switches between: in turn → you → the computer. See [Who starts](#who-starts). |
| <img src="images/key-score-wins.png" width="56" alt=""> | **Your wins** | Number of games you won. |
| <img src="images/key-score-losses.png" width="56" alt=""> | **Computer's wins** | Number of games the computer won. |
| <img src="images/key-score-draws.png" width="56" alt=""> | **Draws** | Number of draws. |
| <img src="images/key-reset.png" width="56" alt=""> | **Reset score** | Sets the three scores back to zero, after a confirmation. See [Score](#score). |
| <img src="images/key-quit.png" width="56" alt=""> | **Quit** | Closes the game and gives you back your usual keys. |

The bottom middle key is not used. The numbers in the pictures are only examples.

> Changing the difficulty or who starts abandons the game in progress. That game is not counted in the score.

## Playing a game

1. In the menu, press **Play**. The 3×3 board appears: each key is a cell.
2. Press an empty cell to put your **X** there. Empty cells show a small dot.
3. The computer answers after half a second. Its last move has a lighter background, so you can see where it played.
4. Keep going until someone lines up three marks, or the board is full.

A press on a cell that is already taken, or while the computer is playing, is ignored.

### End of the game

| You won | You lost |
|---|---|
| <img src="images/board-won.png" width="250" alt="Winning line in green"> | <img src="images/board-lost.png" width="250" alt="Computer's line in red"> |
| Your winning line turns **green**. | The computer's line turns **red**. |

The other cells are dimmed. In a draw, the whole board is dimmed. The score is updated automatically.

**Press any cell to start a new game.**

### Back to the menu

**Press and hold any cell** to go back to the menu. The game in progress is kept: press **Play** to continue it.

## Difficulty levels

| Key | Level | How the computer plays |
|---|---|---|
| <img src="images/key-difficulty-easy.png" width="56" alt=""> | **Easy** (1 green dot) | Wins when it can, otherwise plays at random. |
| <img src="images/key-difficulty-medium.png" width="56" alt=""> | **Medium** (2 yellow dots) | Wins or blocks you when it can, otherwise plays the best move most of the time (60%). |
| <img src="images/key-difficulty-unbeatable.png" width="56" alt=""> | **Unbeatable** (3 red dots) | Plays perfectly: the best you can get is a draw. |

The game starts at **Medium**.

## Who starts

The small green triangle points to the player who starts.

| Key | Setting | Who starts |
|---|---|---|
| <img src="images/key-first-alternate.png" width="56" alt=""> | **In turn** (X and O) | You start the first game, then it alternates with each new game. |
| <img src="images/key-first-player.png" width="56" alt=""> | **You** (X) | You always start. |
| <img src="images/key-first-computer.png" width="56" alt=""> | **The computer** (O) | The computer always starts. |

The game starts with **In turn**.

## Score

The menu shows your wins, the computer's wins and the draws. Each finished game is counted at once.

To reset the score:

1. Press **Reset score**. <img src="images/key-reset-confirm.png" width="40" alt="Red confirmation key"> The key turns red with a check mark.
2. Press it again **within 3 seconds** to confirm. The three scores go back to zero.

If you wait longer or press another key, the reset is cancelled and nothing is erased.

The difficulty, who starts and the score are kept when you quit the game, restart Logi Options+ or restart your computer.

## Questions and troubleshooting

**I can't find the Tic-Tac-Toe action in Logi Options+.**
Check that the plugin is installed and enabled in Logi Options+. Restarting Logi Options+ can also help.

**Nothing happens when I press a cell.**
The cell is already taken, or it is the computer's turn: wait for its move. If the game is over, pressing a cell starts a new one.

**How do I leave the game?**
Open the menu (press and hold a cell), then press **Quit**.

**Is there a Back key?**
No. The game uses all 9 keys. To leave, use **Quit** in the menu.

**I changed the difficulty and my game disappeared.**
That is expected: changing the difficulty or who starts begins a fresh game, and the abandoned game does not count.

## Support

To report a problem or suggest an improvement, open an issue on GitHub:
<https://github.com/FredGagne35/TicTacToe/issues>

---

Tic-Tac-Toe · © 2026 FGagne · [MIT License](../LICENSE)
