namespace Loupedeck.KeypadGamesPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Board rules and computer opponent. Pure functions over a 9-cell board, indexed like the keys:
    /// <code>
    ///   0 1 2
    ///   3 4 5
    ///   6 7 8
    /// </code>
    /// </summary>
    public static class TicTacToeAi
    {
        /// <summary>Probability that the Medium computer plays the perfect move.</summary>
        public const Double MediumAccuracy = 0.6;

        public static readonly IReadOnlyList<Int32[]> Lines = new[]
        {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 },
        };

        /// <returns>The completed line, or <c>null</c> if nobody has three in a row.</returns>
        public static Int32[] FindWinningLine(IReadOnlyList<Mark> board) =>
            Lines.FirstOrDefault(l => board[l[0]] != Mark.None && board[l[0]] == board[l[1]] && board[l[1]] == board[l[2]]);

        public static Boolean IsFull(IReadOnlyList<Mark> board) => board.All(m => m != Mark.None);

        /// <summary>
        /// Chooses the computer's move (O).
        /// Easy: wins if it can, otherwise plays at random.
        /// Medium: wins, blocks, otherwise plays perfectly <see cref="MediumAccuracy"/> of the time.
        /// Unbeatable: full minimax; the best the player can get is a draw.
        /// </summary>
        public static Int32 ChooseMove(Mark[] board, Difficulty difficulty, Random random)
        {
            ArgumentNullException.ThrowIfNull(board);
            ArgumentNullException.ThrowIfNull(random);

            var free = Enumerable.Range(0, board.Length).Where(i => board[i] == Mark.None).ToList();
            if (free.Count == 0)
            {
                throw new InvalidOperationException("The board is full.");
            }

            var win = FindCompletingCell(board, Mark.O);
            if (win >= 0)
            {
                return win;
            }

            switch (difficulty)
            {
                case Difficulty.Easy:
                    return Pick(free, random);

                case Difficulty.Medium:
                    var block = FindCompletingCell(board, Mark.X);
                    if (block >= 0)
                    {
                        return block;
                    }

                    return random.NextDouble() < MediumAccuracy ? BestMove(board, free, random) : Pick(free, random);

                default:
                    return BestMove(board, free, random);
            }
        }

        /// <returns>The empty cell that completes a line of two <paramref name="mark"/>, or -1.</returns>
        private static Int32 FindCompletingCell(Mark[] board, Mark mark)
        {
            foreach (var line in Lines)
            {
                var empty = line.Where(i => board[i] == Mark.None).ToArray();
                if (empty.Length == 1 && line.Count(i => board[i] == mark) == 2)
                {
                    return empty[0];
                }
            }

            return -1;
        }

        // Best minimax move; ties are broken at random so games vary.
        private static Int32 BestMove(Mark[] board, List<Int32> free, Random random)
        {
            var bestScore = Int32.MinValue;
            var candidates = new List<Int32>();
            foreach (var cell in free)
            {
                board[cell] = Mark.O;
                var score = Minimax(board, computerTurn: false, depth: 1);
                board[cell] = Mark.None;

                if (score > bestScore)
                {
                    bestScore = score;
                    candidates.Clear();
                }

                if (score == bestScore)
                {
                    candidates.Add(cell);
                }
            }

            return Pick(candidates, random);
        }

        // Score from the computer's point of view: faster wins and slower losses score higher.
        private static Int32 Minimax(Mark[] board, Boolean computerTurn, Int32 depth)
        {
            var line = FindWinningLine(board);
            if (line != null)
            {
                return board[line[0]] == Mark.O ? 10 - depth : depth - 10;
            }

            var best = computerTurn ? Int32.MinValue : Int32.MaxValue;
            var anyMove = false;
            for (var cell = 0; cell < board.Length; cell++)
            {
                if (board[cell] != Mark.None)
                {
                    continue;
                }

                anyMove = true;
                board[cell] = computerTurn ? Mark.O : Mark.X;
                var score = Minimax(board, !computerTurn, depth + 1);
                board[cell] = Mark.None;
                best = computerTurn ? Math.Max(best, score) : Math.Min(best, score);
            }

            return anyMove ? best : 0;
        }

        private static Int32 Pick(List<Int32> cells, Random random) => cells[random.Next(cells.Count)];
    }
}
