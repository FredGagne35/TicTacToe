namespace Loupedeck.KeypadGamesPlugin
{
    /// <summary>
    /// Keys of the game menu. The value of each item is its key, in reading order:
    /// <code>
    ///   Play        Difficulty  FirstPlayer
    ///   Wins        Losses      Draws
    ///   ResetScore  (unused)    Quit
    /// </code>
    /// </summary>
    public enum TicTacToeMenuItem
    {
        Play = 0,
        Difficulty = 1,
        FirstPlayer = 2,
        Wins = 3,
        Losses = 4,
        Draws = 5,
        ResetScore = 6,
        Unused = 7,
        Quit = 8,
    }
}
