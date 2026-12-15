namespace Loupedeck.KeypadGamesPlugin
{
    using System;

    /// <summary>Settings stored by the plugin service, kept between sessions.</summary>
    internal sealed class PluginSettingsStore : ISettingsStore
    {
        private readonly Plugin _plugin;

        public PluginSettingsStore(Plugin plugin)
        {
            this._plugin = plugin ?? throw new ArgumentNullException(nameof(plugin));
        }

        public String Get(String name) => this._plugin.TryGetPluginSetting(name, out var value) ? value : null;

        public void Set(String name, String value) => this._plugin.SetPluginSetting(name, value, false);
    }
}
