namespace Loupedeck.KeypadGamesPlugin
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// State of the tic-tac-toe game: board, turns, settings and score. The player has X and the
    /// computer has O. Thread-safe: key presses and the computer's delayed move may come from
    /// different threads.
    /// </summary>
    public sealed class TicTacToeGame : IDisposable
    {
        public const Int32 CellCount = 9;

        // Delay before the computer answers, so the player sees their own move first.
        private const Int32 ComputerDelayMs = 450;

        private const String DifficultySetting = "tictactoe.difficulty";
        private const String FirstPlayerSetting = "tictactoe.firstplayer";
        private const String ScoreSetting = "tictactoe.score";

        private readonly Object _lock = new();
        private readonly Random _random = new();
        private readonly Mark[] _board = new Mark[CellCount];
        private readonly ISettingsStore _settings;

        private Difficulty _difficulty = Difficulty.Medium;
        private FirstPlayer _firstPlayer = FirstPlayer.Alternate;
        private GameOutcome _outcome = GameOutcome.Playing;
        private Int32 _lastComputerMove = -1;
        private Int32[] _winningLine;
        private Int32 _wins;
        private Int32 _losses;
        private Int32 _draws;

        // Incremented whenever the board is cleared: a pending computer move for an older board is dropped.
        private Int32 _generation;

        // False until a game is started, and again after a setting change abandons the game.
        private Boolean _gameStarted;

        // The computer started the previous game, so that the player starts the first alternating one.
        private Boolean _playerStartedCurrentGame;
        private Boolean _disposed;

        public TicTacToeGame(ISettingsStore settings)
        {
            this._settings = settings ?? throw new ArgumentNullException(nameof(settings));
            this.LoadSettings();
        }

        /// <summary>Raised after any change of the board, settings or score (possibly from a worker thread).</summary>
        public event EventHandler Changed;

        /// <summary>A consistent copy of the whole state, for drawing.</summary>
        public TicTacToeSnapshot GetSnapshot()
        {
            lock (this._lock)
            {
                return new TicTacToeSnapshot(
                    (Mark[])this._board.Clone(), this._outcome, this._lastComputerMove, this._winningLine,
                    this._difficulty, this._firstPlayer, this._wins, this._losses, this._draws);
            }
        }

        /// <summary>Continues the game in progress, or starts a new one if there is none.</summary>
        public void Resume()
        {
            lock (this._lock)
            {
                if (this._disposed || (this._gameStarted && this._outcome == GameOutcome.Playing))
                {
                    return;
                }

                this.StartNewGameLocked();
            }

            this.OnChanged();
        }

        /// <summary>Handles a press on a cell: plays X, or starts a new game if the current one is over.</summary>
        public void Press(Int32 cell)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(cell);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(cell, CellCount);

            lock (this._lock)
            {
                if (this._disposed)
                {
                    return;
                }

                if (!this._gameStarted || this._outcome != GameOutcome.Playing)
                {
                    this.StartNewGameLocked();
                }
                else if (this.IsComputerTurnLocked() || this._board[cell] != Mark.None)
                {
                    return; // Not the player's turn, or cell already taken.
                }
                else
                {
                    this._board[cell] = Mark.X;
                    this._lastComputerMove = -1;
                    this.UpdateOutcomeLocked();
                    if (this._outcome == GameOutcome.Playing)
                    {
                        this.ScheduleComputerMoveLocked();
                    }
                }
            }

            this.OnChanged();
        }

        /// <summary>Cycles Easy → Medium → Unbeatable. The game in progress is abandoned.</summary>
        public void NextDifficulty()
        {
            lock (this._lock)
            {
                this._difficulty = Next(this._difficulty);
                this._settings.Set(DifficultySetting, this._difficulty.ToString());
                this.AbandonGameLocked();
            }

            this.OnChanged();
        }

        /// <summary>Cycles Alternate → Player → Computer. The game in progress is abandoned.</summary>
        public void NextFirstPlayer()
        {
            lock (this._lock)
            {
                this._firstPlayer = Next(this._firstPlayer);
                this._settings.Set(FirstPlayerSetting, this._firstPlayer.ToString());
                this._playerStartedCurrentGame = false;
                this.AbandonGameLocked();
            }

            this.OnChanged();
        }

        public void ResetScore()
        {
            lock (this._lock)
            {
                this._wins = this._losses = this._draws = 0;
                this.SaveScoreLocked();
            }

            this.OnChanged();
        }

        public void Dispose()
        {
            lock (this._lock)
            {
                this._disposed = true;
                this._generation++;
            }

            this.Changed = null;
        }

        private static T Next<T>(T value)
            where T : struct, Enum
        {
            var values = Enum.GetValues<T>();
            return values[(Array.IndexOf(values, value) + 1) % values.Length];
        }

        private void LoadSettings()
        {
            if (Enum.TryParse<Difficulty>(this._settings.Get(DifficultySetting), out var difficulty) && Enum.IsDefined(difficulty))
            {
                this._difficulty = difficulty;
            }

            if (Enum.TryParse<FirstPlayer>(this._settings.Get(FirstPlayerSetting), out var firstPlayer) && Enum.IsDefined(firstPlayer))
            {
                this._firstPlayer = firstPlayer;
            }

            var score = this._settings.Get(ScoreSetting)?.Split(',');
            if (score?.Length == 3
                && Int32.TryParse(score[0], out var wins) && wins >= 0
                && Int32.TryParse(score[1], out var losses) && losses >= 0
                && Int32.TryParse(score[2], out var draws) && draws >= 0)
            {
                this._wins = wins;
                this._losses = losses;
                this._draws = draws;
            }
        }

        // Whoever started has played one more move than the other when it is the other's turn.
        private Boolean IsComputerTurnLocked()
        {
            var moves = Array.FindAll(this._board, m => m != Mark.None).Length;
            return this._playerStartedCurrentGame ? moves % 2 == 1 : moves % 2 == 0;
        }

        private void ClearBoardLocked()
        {
            this._generation++;
            Array.Clear(this._board);
            this._outcome = GameOutcome.Playing;
            this._winningLine = null;
            this._lastComputerMove = -1;
        }

        private void AbandonGameLocked()
        {
            this.ClearBoardLocked();
            this._gameStarted = false;
        }

        private void StartNewGameLocked()
        {
            this.ClearBoardLocked();
            this._gameStarted = true;
            this._playerStartedCurrentGame = this._firstPlayer switch
            {
                FirstPlayer.Player => true,
                FirstPlayer.Computer => false,
                _ => !this._playerStartedCurrentGame,
            };

            if (!this._playerStartedCurrentGame)
            {
                this.ScheduleComputerMoveLocked();
            }
        }

        private void ScheduleComputerMoveLocked()
        {
            var generation = this._generation;
            Task.Delay(ComputerDelayMs).ContinueWith(_ => this.PlayComputerMove(generation), TaskScheduler.Default);
        }

        private void PlayComputerMove(Int32 generation)
        {
            try
            {
                lock (this._lock)
                {
                    if (generation != this._generation || this._outcome != GameOutcome.Playing)
                    {
                        return; // The board was cleared or the game disposed in the meantime.
                    }

                    var cell = TicTacToeAi.ChooseMove(this._board, this._difficulty, this._random);
                    this._board[cell] = Mark.O;
                    this._lastComputerMove = cell;
                    this.UpdateOutcomeLocked();
                }

                this.OnChanged();
            }
            catch (Exception ex)
            {
                PluginLog.Error(ex, "Tic-tac-toe: computer move failed");
            }
        }

        private void UpdateOutcomeLocked()
        {
            var line = TicTacToeAi.FindWinningLine(this._board);
            if (line != null)
            {
                this._winningLine = line;
                this._outcome = this._board[line[0]] == Mark.X ? GameOutcome.PlayerWins : GameOutcome.ComputerWins;
            }
            else if (TicTacToeAi.IsFull(this._board))
            {
                this._outcome = GameOutcome.Draw;
            }
            else
            {
                return;
            }

            switch (this._outcome)
            {
                case GameOutcome.PlayerWins: this._wins++; break;
                case GameOutcome.ComputerWins: this._losses++; break;
                default: this._draws++; break;
            }

            this.SaveScoreLocked();
        }

        private void SaveScoreLocked() => this._settings.Set(ScoreSetting, $"{this._wins},{this._losses},{this._draws}");

        private void OnChanged() => this.Changed?.Invoke(this, EventArgs.Empty);
    }
}
