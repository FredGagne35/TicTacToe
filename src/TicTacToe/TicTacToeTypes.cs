namespace Loupedeck.KeypadGamesPlugin
{
    /// <summary>Content of a cell. The player has X, the computer has O.</summary>
    public enum Mark
    {
        None,
        X,
        O,
    }

    public enum Difficulty
    {
        Easy,
        Medium,
        Unbeatable,
    }

    /// <summary>Who plays the first move of a game.</summary>
    public enum FirstPlayer
    {
        /// <summary>The player and the computer take turns starting.</summary>
        Alternate,
        Player,
        Computer,
    }

    public enum GameOutcome
    {
        Playing,
        PlayerWins,
        ComputerWins,
        Draw,
    }
}
