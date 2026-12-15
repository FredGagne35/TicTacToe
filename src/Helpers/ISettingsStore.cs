namespace Loupedeck.KeypadGamesPlugin
{
    using System;

    /// <summary>
    /// Persistent key/value settings (difficulty, score...). Keeps the game logic
    /// independent from the plugin SDK.
    /// </summary>
    public interface ISettingsStore
    {
        /// <returns>The stored value, or <c>null</c> if the setting does not exist.</returns>
        String Get(String name);

        void Set(String name, String value);
    }
}
