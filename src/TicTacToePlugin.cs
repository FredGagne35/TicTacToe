namespace Loupedeck.TicTacToePlugin
{
    using System;

    /// <summary>
    /// Tic-Tac-Toe: play against the computer directly on the display keys of the device,
    /// on a page of 9 keys opened from a single action.
    /// </summary>
    public class TicTacToePlugin : Plugin
    {
        public TicTacToePlugin()
        {
            PluginLog.Init(this.Log);
            this._ticTacToe = new Lazy<TicTacToeGame>(() => new TicTacToeGame(new PluginSettingsStore(this)));
        }

        public override Boolean UsesApplicationApiOnly => true;

        public override Boolean HasNoApplication => true;

        private readonly Lazy<TicTacToeGame> _ticTacToe;

        /// <summary>The tic-tac-toe game shared by all of its keys, created on first use.</summary>
        public TicTacToeGame TicTacToe => this._ticTacToe.Value;

        public override void Load()
        {
#if DEBUG
            DevTools.ExportTilesIfRequested();
#endif
        }

        public override void Unload()
        {
            if (this._ticTacToe.IsValueCreated)
            {
                this._ticTacToe.Value.Dispose();
            }
        }
    }
}
