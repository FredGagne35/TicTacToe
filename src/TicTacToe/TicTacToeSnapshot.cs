namespace Loupedeck.KeypadGamesPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>Immutable copy of the game state, taken under the game lock.</summary>
    public sealed record TicTacToeSnapshot(
        IReadOnlyList<Mark> Board,
        GameOutcome Outcome,
        Int32 LastComputerMove,
        IReadOnlyList<Int32> WinningLine,
        Difficulty Difficulty,
        FirstPlayer FirstPlayer,
        Int32 Wins,
        Int32 Losses,
        Int32 Draws)
    {
        public Boolean IsOnWinningLine(Int32 cell) => this.WinningLine?.Contains(cell) == true;
    }
}
