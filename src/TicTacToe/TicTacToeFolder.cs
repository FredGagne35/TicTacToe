namespace Loupedeck.KeypadGamesPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    /// <summary>
    /// The whole game in one key: place it anywhere, press it to open the game on the 9 keys.
    /// It opens on a menu (<see cref="TicTacToeMenuItem"/>); Play shows the 3×3 board.
    /// On the board, a short press plays a cell and a long press returns to the menu.
    /// </summary>
    public class TicTacToeFolder : PluginDynamicFolder
    {
        private const Int32 KeyCount = TicTacToeGame.CellCount;

        // Time allowed for the second press that confirms a score reset.
        private const Int32 ResetConfirmationMs = 3000;

        private enum Screen
        {
            Menu,
            Board,
        }

        private TicTacToeGame _game;
        private volatile Screen _screen = Screen.Menu;

        // Incremented on each reset request, so that an older confirmation timeout is ignored.
        private Int32 _resetRequest;
        private volatile Boolean _confirmingReset;

        // Key pressed and not yet released, and whether that press became a long press.
        private String _pressedKey;
        private Boolean _longPressHandled;
        private DateTime _lastButtonEvent = DateTime.MinValue;

        public TicTacToeFolder()
        {
            this.DisplayName = "Tic-Tac-Toe";
            this.GroupName = "Tic-Tac-Toe"; // Same word in every language: no translation needed.
        }

        public override Boolean Load()
        {
            this._game = ((KeypadGamesPlugin)this.Plugin).TicTacToe;
            this._game.Changed += this.OnGameChanged;
            return true;
        }

        public override Boolean Unload()
        {
            if (this._game != null)
            {
                this._game.Changed -= this.OnGameChanged;
            }

            return true;
        }

        // The game always opens on its menu; the game in progress is kept behind Play.
        public override Boolean Activate()
        {
            this._screen = Screen.Menu;
            this._confirmingReset = false;
            return true;
        }

        // The game needs all 9 keys, so the automatic Back key must stay out of the key area.
        // ButtonArea puts it in the top-left corner, and the plugin service treats None as
        // "device default" (ButtonArea on a keypad). EncoderArea sends it to the dials instead,
        // which a keypad does not have. The menu has its own Quit key.
        public override PluginDynamicFolderNavigation GetNavigationArea(DeviceType deviceType) => PluginDynamicFolderNavigation.EncoderArea;

        public override IEnumerable<String> GetButtonPressActionNames(DeviceType deviceType) =>
            Enumerable.Range(0, KeyCount).Select(key => this.CreateCommandName(key.ToString()));

        public override String GetButtonDisplayName(PluginImageSize imageSize) => this.DisplayName;

        public override BitmapImage GetButtonImage(PluginImageSize imageSize) => TicTacToeTiles.LaunchKey(imageSize);

        // The tiles speak for themselves: no text under them.
        public override String GetCommandDisplayName(String actionParameter, PluginImageSize imageSize) => "";

        public override BitmapImage GetCommandImage(String actionParameter, PluginImageSize imageSize)
        {
            if (this._game == null || !TryParseKey(actionParameter, out var key))
            {
                return null;
            }

            var game = this._game.GetSnapshot();
            return this._screen == Screen.Board
                ? TicTacToeTiles.Cell(imageSize, game, key)
                : TicTacToeTiles.MenuKey(imageSize, game, (TicTacToeMenuItem)key, this._confirmingReset);
        }

        // Presses are handled here to tell a short press from a long press.
        public override Boolean ProcessButtonEvent2(String actionParameter, DeviceButtonEvent2 buttonEvent)
        {
            this._lastButtonEvent = DateTime.UtcNow;
            switch (buttonEvent?.EventType)
            {
                case DeviceButtonEventType.Press:
                    this._pressedKey = actionParameter;
                    this._longPressHandled = false;
                    break;

                case DeviceButtonEventType.LongPress:
                    this._longPressHandled = true;
                    if (this._screen == Screen.Board)
                    {
                        this.Show(Screen.Menu);
                    }

                    break;

                case DeviceButtonEventType.Release:
                    if (!this._longPressHandled && this._pressedKey == actionParameter)
                    {
                        this.OnKeyPressed(actionParameter);
                    }

                    this._pressedKey = null;
                    this._longPressHandled = false;
                    break;
            }

            return true;
        }

        // Fallback for a device that sends plain commands instead of button events.
        public override void RunCommand(String actionParameter)
        {
            if ((DateTime.UtcNow - this._lastButtonEvent).TotalSeconds >= 2)
            {
                this.OnKeyPressed(actionParameter);
            }
        }

        private void OnKeyPressed(String actionParameter)
        {
            if (this._game == null || !TryParseKey(actionParameter, out var key))
            {
                return;
            }

            if (this._screen == Screen.Board)
            {
                this._game.Press(key);
                return;
            }

            var item = (TicTacToeMenuItem)key;
            if (item != TicTacToeMenuItem.ResetScore && this._confirmingReset)
            {
                this.SetConfirmingReset(false);
            }

            switch (item)
            {
                case TicTacToeMenuItem.Play:
                    this._game.Resume();
                    this.Show(Screen.Board);
                    break;

                case TicTacToeMenuItem.Difficulty:
                    this._game.NextDifficulty();
                    break;

                case TicTacToeMenuItem.FirstPlayer:
                    this._game.NextFirstPlayer();
                    break;

                case TicTacToeMenuItem.ResetScore:
                    this.OnResetScorePressed();
                    break;

                case TicTacToeMenuItem.Quit:
                    this.Close();
                    break;
            }
        }

        // First press arms the reset (the key turns red), a second press within the delay confirms it.
        private void OnResetScorePressed()
        {
            if (this._confirmingReset)
            {
                this.SetConfirmingReset(false);
                this._game.ResetScore();
                return;
            }

            this.SetConfirmingReset(true);
            var request = this._resetRequest;
            Task.Delay(ResetConfirmationMs).ContinueWith(
                _ =>
                {
                    if (request == this._resetRequest && this._confirmingReset)
                    {
                        this.SetConfirmingReset(false);
                    }
                },
                TaskScheduler.Default);
        }

        private void SetConfirmingReset(Boolean confirming)
        {
            this._resetRequest++;
            this._confirmingReset = confirming;
            this.CommandImageChanged(((Int32)TicTacToeMenuItem.ResetScore).ToString());
        }

        private void Show(Screen screen)
        {
            this._confirmingReset = false;
            this._screen = screen;
            this.RefreshAllKeys();
        }

        private void OnGameChanged(Object sender, EventArgs e) => this.RefreshAllKeys();

        private void RefreshAllKeys()
        {
            for (var key = 0; key < KeyCount; key++)
            {
                this.CommandImageChanged(key.ToString());
            }
        }

        private static Boolean TryParseKey(String actionParameter, out Int32 key) =>
            Int32.TryParse(actionParameter, out key) && key >= 0 && key < KeyCount;
    }
}
