namespace Loupedeck.KeypadGamesPlugin
{
    using System;

    /// <summary>
    /// Tic-tac-toe tiles, drawn at runtime with no words, so they need no translation.
    /// <list type="bullet">
    /// <item>Board: X (player) is a cyan cross, O (computer) an orange ring, an empty cell a small dot.
    /// The computer's last move has a lighter background. When the game is over, the winning line is
    /// on green (won) or red (lost) and the rest is dimmed; a draw dims everything.</item>
    /// <item>Menu: play, difficulty (1 to 3 pips), first player, score (X wins, O wins, = draws),
    /// score reset (asks for a second press on a red key), quit.</item>
    /// </list>
    /// </summary>
    internal static class TicTacToeTiles
    {
        private static readonly BitmapColor Background = new(22, 24, 30);
        private static readonly BitmapColor LastMoveBackground = new(44, 48, 60);
        private static readonly BitmapColor WinBackground = new(36, 110, 52);
        private static readonly BitmapColor LossBackground = new(150, 36, 36);
        private static readonly BitmapColor Faint = new(70, 74, 86);
        private static readonly BitmapColor Text = new(232, 234, 240);
        private static readonly BitmapColor XColor = new(79, 195, 247);
        private static readonly BitmapColor OColor = new(255, 167, 38);
        private static readonly BitmapColor Go = new(102, 187, 106);

        private static readonly BitmapColor[] DifficultyColors =
        {
            new(102, 187, 106), // Easy
            new(255, 202, 40),  // Medium
            new(239, 83, 80),   // Unbeatable
        };

        private const Single DimFactor = 0.3f;

        public static BitmapImage LaunchKey(PluginImageSize size)
        {
            using var b = new BitmapBuilder(size);
            DrawLaunchKey(b);
            return b.ToImage();
        }

        public static BitmapImage Cell(PluginImageSize size, TicTacToeSnapshot game, Int32 cell)
        {
            using var b = new BitmapBuilder(size);
            DrawCell(b, game, cell);
            return b.ToImage();
        }

        /// <param name="confirmingReset">The score reset key is waiting for its confirmation press.</param>
        public static BitmapImage MenuKey(PluginImageSize size, TicTacToeSnapshot game, TicTacToeMenuItem item, Boolean confirmingReset)
        {
            using var b = new BitmapBuilder(size);
            DrawMenuKey(b, game, item, confirmingReset);
            return b.ToImage();
        }

        private static void DrawCell(BitmapBuilder b, TicTacToeSnapshot game, Int32 cell)
        {
            var background = Background;
            var dim = false;
            if (game.Outcome == GameOutcome.Playing)
            {
                if (cell == game.LastComputerMove)
                {
                    background = LastMoveBackground;
                }
            }
            else if (game.IsOnWinningLine(cell))
            {
                background = game.Outcome == GameOutcome.PlayerWins ? WinBackground : LossBackground;
            }
            else
            {
                dim = true;
            }

            b.Clear(background);
            Single cx = b.Width / 2f, cy = b.Height / 2f, side = Math.Min(b.Width, b.Height);
            switch (game.Board[cell])
            {
                case Mark.X:
                    DrawX(b, cx, cy, side * 0.24f, side * 0.1f, dim ? Dim(XColor) : XColor);
                    break;

                case Mark.O:
                    DrawO(b, cx, cy, side * 0.25f, side * 0.09f, dim ? Dim(OColor) : OColor);
                    break;

                default:
                    if (!dim)
                    {
                        b.FillCircle(cx, cy, Math.Max(2f, side * 0.035f), Faint);
                    }

                    break;
            }
        }

        private static void DrawMenuKey(BitmapBuilder b, TicTacToeSnapshot game, TicTacToeMenuItem item, Boolean confirmingReset)
        {
            b.Clear(Background);
            Single w = b.Width, h = b.Height, cx = w / 2, cy = h / 2, side = Math.Min(w, h);

            switch (item)
            {
                case TicTacToeMenuItem.Play:
                    FillTriangle(b, cx - side * 0.16f, cy - side * 0.26f, cx - side * 0.16f, cy + side * 0.26f, cx + side * 0.28f, cy, Go);
                    break;

                case TicTacToeMenuItem.Difficulty:
                {
                    // One pip per difficulty step, lit up to the current one.
                    var color = DifficultyColors[(Int32)game.Difficulty];
                    var count = DifficultyColors.Length;
                    for (var i = 0; i < count; i++)
                    {
                        var x = cx + (i - (count - 1) / 2f) * side * 0.26f;
                        b.FillCircle(x, cy, side * 0.09f, i <= (Int32)game.Difficulty ? color : Faint);
                    }

                    break;
                }

                case TicTacToeMenuItem.FirstPlayer:
                {
                    // A small "go" triangle above whoever starts: X (player), O (computer), or both in turn.
                    FillTriangle(b, cx - side * 0.07f, h * 0.14f, cx - side * 0.07f, h * 0.34f, cx + side * 0.1f, h * 0.24f, Go);
                    var y = h * 0.62f;
                    switch (game.FirstPlayer)
                    {
                        case FirstPlayer.Player:
                            DrawX(b, cx, y, side * 0.17f, side * 0.08f, XColor);
                            break;
                        case FirstPlayer.Computer:
                            DrawO(b, cx, y, side * 0.18f, side * 0.075f, OColor);
                            break;
                        default:
                            DrawX(b, cx - side * 0.2f, y, side * 0.13f, side * 0.07f, XColor);
                            DrawO(b, cx + side * 0.2f, y, side * 0.14f, side * 0.065f, OColor);
                            break;
                    }

                    break;
                }

                case TicTacToeMenuItem.Wins:
                    DrawX(b, cx, h * 0.3f, side * 0.13f, side * 0.07f, XColor);
                    DrawScore(b, game.Wins);
                    break;

                case TicTacToeMenuItem.Losses:
                    DrawO(b, cx, h * 0.3f, side * 0.14f, side * 0.065f, OColor);
                    DrawScore(b, game.Losses);
                    break;

                case TicTacToeMenuItem.Draws:
                    b.DrawLine(cx - side * 0.14f, h * 0.25f, cx + side * 0.14f, h * 0.25f, Text, side * 0.065f);
                    b.DrawLine(cx - side * 0.14f, h * 0.36f, cx + side * 0.14f, h * 0.36f, Text, side * 0.065f);
                    DrawScore(b, game.Draws);
                    break;

                case TicTacToeMenuItem.ResetScore:
                    if (confirmingReset)
                    {
                        // Second press confirms: check mark on red.
                        b.Clear(LossBackground);
                        var t = side * 0.09f;
                        b.DrawLine(cx - side * 0.22f, cy + side * 0.02f, cx - side * 0.06f, cy + side * 0.18f, Text, t);
                        b.DrawLine(cx - side * 0.06f, cy + side * 0.18f, cx + side * 0.24f, cy - side * 0.16f, Text, t);
                    }
                    else
                    {
                        DrawScoreSheet(b, w, h, side);
                    }

                    break;

                case TicTacToeMenuItem.Quit:
                {
                    // Door frame open on the left, arrow leaving through it.
                    var t = Math.Max(2f, side * 0.06f);
                    Single right = w * 0.74f, top = h * 0.24f, bottom = h * 0.76f, frameLeft = w * 0.52f;
                    b.DrawLine(frameLeft, top, right, top, Text, t);
                    b.DrawLine(right, top, right, bottom, Text, t);
                    b.DrawLine(right, bottom, frameLeft, bottom, Text, t);
                    Single tip = w * 0.2f, tail = w * 0.58f, head = side * 0.13f;
                    b.DrawLine(tip, cy, tail, cy, Text, t);
                    b.DrawLine(tip, cy, tip + head, cy - head, Text, t);
                    b.DrawLine(tip, cy, tip + head, cy + head, Text, t);
                    break;
                }
            }
        }

        // Number in the lower half of a score key.
        private static void DrawScore(BitmapBuilder b, Int32 value)
        {
            var text = value > 9999 ? "9999+" : value.ToString();
            var fontSize = (Int32)(b.Height * (text.Length > 3 ? 0.24f : 0.34f));
            var top = (Int32)(b.Height * 0.46f);
            b.DrawText(text, 0, top, b.Width, (Int32)(b.Height * 0.44f), Text, fontSize, (Int32)(fontSize * 1.1f), 0, null);
        }

        // Score sheet with a small red cross in its corner.
        private static void DrawScoreSheet(BitmapBuilder b, Single w, Single h, Single side)
        {
            Single left = w * 0.27f, top = h * 0.2f, right = w * 0.67f, bottom = h * 0.76f, t = Math.Max(2f, side * 0.045f);
            b.DrawLine(left, top, right, top, Text, t);
            b.DrawLine(right, top, right, bottom, Text, t);
            b.DrawLine(right, bottom, left, bottom, Text, t);
            b.DrawLine(left, bottom, left, top, Text, t);
            for (var i = 1; i <= 3; i++)
            {
                var y = top + (bottom - top) * i / 4;
                b.DrawLine(left + w * 0.07f, y, right - w * 0.07f, y, Text, t * 0.7f);
            }

            b.FillCircle(w * 0.7f, h * 0.74f, side * 0.17f, Background);
            DrawX(b, w * 0.7f, h * 0.74f, side * 0.1f, side * 0.07f, DifficultyColors[2]);
        }

        // Game key and plugin icon: a small finished board.
        private static void DrawLaunchKey(BitmapBuilder b)
        {
            b.Clear(Background);
            Single side = Math.Min(b.Width, b.Height), cell = side * 0.26f, t = side * 0.025f;
            Single originX = (b.Width - cell * 3) / 2, originY = (b.Height - cell * 3) / 2;
            for (var i = 1; i < 3; i++)
            {
                b.DrawLine(originX + i * cell, originY, originX + i * cell, originY + 3 * cell, Faint, t);
                b.DrawLine(originX, originY + i * cell, originX + 3 * cell, originY + i * cell, Faint, t);
            }

            var marks = new[] { Mark.X, Mark.None, Mark.O, Mark.None, Mark.X, Mark.O, Mark.O, Mark.None, Mark.X };
            for (var i = 0; i < marks.Length; i++)
            {
                var cx = originX + (i % 3 + 0.5f) * cell;
                var cy = originY + (i / 3 + 0.5f) * cell;
                if (i % 4 == 0)
                {
                    // Winning diagonal, as in the game.
                    b.FillRectangle((Int32)(cx - cell / 2 + t), (Int32)(cy - cell / 2 + t), (Int32)(cell - 2 * t), (Int32)(cell - 2 * t), WinBackground);
                }

                if (marks[i] == Mark.X)
                {
                    DrawX(b, cx, cy, cell * 0.28f, cell * 0.11f, XColor);
                }
                else if (marks[i] == Mark.O)
                {
                    DrawO(b, cx, cy, cell * 0.3f, cell * 0.1f, OColor);
                }
            }
        }

        private static void DrawX(BitmapBuilder b, Single cx, Single cy, Single half, Single thickness, BitmapColor color)
        {
            b.DrawLine(cx - half, cy - half, cx + half, cy + half, color, thickness);
            b.DrawLine(cx - half, cy + half, cx + half, cy - half, color, thickness);
        }

        private static void DrawO(BitmapBuilder b, Single cx, Single cy, Single radius, Single thickness, BitmapColor color) =>
            b.DrawArc((Int32)cx, (Int32)cy, (Int32)radius, 0, 360, color, thickness);

        // Filled triangle: lines fanned from the tip to every point of the opposite side.
        private static void FillTriangle(BitmapBuilder b, Single ax, Single ay, Single bx, Single by, Single tipX, Single tipY, BitmapColor color)
        {
            var steps = (Int32)Math.Ceiling(Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay))) * 2;
            for (var i = 0; i <= steps; i++)
            {
                var k = (Single)i / steps;
                b.DrawLine(tipX, tipY, ax + (bx - ax) * k, ay + (by - ay) * k, color, 1.5f);
            }
        }

        private static BitmapColor Dim(BitmapColor c) => new(
            (Byte)(Background.R + (c.R - Background.R) * DimFactor),
            (Byte)(Background.G + (c.G - Background.G) * DimFactor),
            (Byte)(Background.B + (c.B - Background.B) * DimFactor));

#if DEBUG
        /// <summary>Exports sample tiles and the plugin icon as PNG files, for visual checks.</summary>
        public static void ExportPreviews(String folder)
        {
            System.IO.Directory.CreateDirectory(folder);

            void Save(String name, Int32 size, Action<BitmapBuilder> draw)
            {
                using var b = new BitmapBuilder(size, size);
                draw(b);
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder, name + ".png"), b.ToArray(BitmapImageFormat.Png));
            }

            var n = Mark.None;
            var playing = new TicTacToeSnapshot(
                new[] { Mark.X, n, Mark.O, n, Mark.X, n, n, n, Mark.O }, GameOutcome.Playing, 8, null,
                Difficulty.Medium, FirstPlayer.Alternate, 12, 7, 1234);
            var won = playing with { Board = new[] { Mark.X, n, Mark.O, n, Mark.X, Mark.O, n, n, Mark.X }, Outcome = GameOutcome.PlayerWins, WinningLine = new[] { 0, 4, 8 } };
            var lost = playing with { Board = new[] { Mark.X, Mark.X, Mark.O, n, Mark.O, n, Mark.O, n, Mark.X }, Outcome = GameOutcome.ComputerWins, WinningLine = new[] { 2, 4, 6 } };

            foreach (var (name, state) in new[] { ("playing", playing), ("won", won), ("lost", lost) })
            {
                for (var cell = 0; cell < TicTacToeGame.CellCount; cell++)
                {
                    Save($"{name}-cell{cell}", 90, b => DrawCell(b, state, cell));
                }
            }

            foreach (var item in Enum.GetValues<TicTacToeMenuItem>())
            {
                Save($"menu-{(Int32)item}", 90, b => DrawMenuKey(b, playing, item, false));
            }

            Save("menu-difficulty-easy", 90, b => DrawMenuKey(b, playing with { Difficulty = Difficulty.Easy }, TicTacToeMenuItem.Difficulty, false));
            Save("menu-difficulty-unbeatable", 90, b => DrawMenuKey(b, playing with { Difficulty = Difficulty.Unbeatable }, TicTacToeMenuItem.Difficulty, false));
            Save("menu-first-player", 90, b => DrawMenuKey(b, playing with { FirstPlayer = FirstPlayer.Player }, TicTacToeMenuItem.FirstPlayer, false));
            Save("menu-first-computer", 90, b => DrawMenuKey(b, playing with { FirstPlayer = FirstPlayer.Computer }, TicTacToeMenuItem.FirstPlayer, false));
            Save("menu-reset-confirm", 90, b => DrawMenuKey(b, playing, TicTacToeMenuItem.ResetScore, true));
            Save("Icon256x256", 256, DrawLaunchKey);
            Save("launch-key", 90, DrawLaunchKey);
        }
#endif
    }
}
